#!/usr/bin/env python3
"""修复 drive_mech.py 的双层目录 bug：不重跑 Cpp2IL，只补 csdecomp 反编译 + 类抽取 + summary 更新。
根因：subprocess cwd=d 且 --output-to d（相对路径）→ DLL 落在 out_m{k}/out_m{k}/umamusume.dll，
csdecomp 按单层路径找不到 dll，异常被 DEVNULL 吞掉，mech_src 空。"""
import json,os,re,subprocess,gzip

WORK=os.environ['WORK']; CS=os.environ['CSDECOMP']; MAP=os.environ['MAP']
clusters=json.load(open('mech_clusters.json'))
rows=[l.rstrip('\n').split('\t') for l in gzip.open(MAP,'rt',encoding='utf-8',errors='replace') if l.strip()]
rows=[r for r in rows if len(r)>=3]
os.makedirs('mech_src',exist_ok=True)
NS=re.compile(r'^namespace\s+([\w\.]+)')
def extract(text, targets):
    lines=text.split('\n'); res={}
    decls={}
    for simple in targets:
        decls[simple]=re.compile(r'^\s*(?:\[[^\]]*\]\s*)*(?:public|internal|private|protected|static|sealed|abstract|partial|readonly|\s)*(?:class|struct|interface)\s+'+re.escape(simple)+r'\b')
    for i,l in enumerate(lines):
        for simple,rx in decls.items():
            if not rx.match(l): continue
            ns=''
            for j in range(i,max(-1,i-60),-1):
                m=NS.match(lines[j])
                if m: ns=m.group(1); break
            depth=0;started=False;buf=[]
            for j in range(i,min(len(lines),i+20000)):
                buf.append(lines[j]);depth+=lines[j].count('{')-lines[j].count('}')
                if '{' in lines[j]:started=True
                if started and depth<=0:break
            body='\n'.join(buf)
            full=f'{ns}.{simple}' if ns else simple
            res.setdefault(full,[]).append(body)
    return res

summary=json.load(open('mech_summary.json'))
for k,(s,cnt) in enumerate(clusters):
    dll=f'out_m{k}/out_m{k}/umamusume.dll'
    csdir=f'out_m{k}/cs'
    r=subprocess.run(['dotnet',CS,dll,csdir],capture_output=True,text=True,timeout=900)
    tail=(r.stdout or '').strip().split('\n')[-1] if (r.stdout or '').strip() else f'rc={r.returncode}'
    csf=f'{csdir}/umamusume.cs'
    if not os.path.exists(csf):
        print(f'cluster {k}: csdecomp 无产物（{tail}）',flush=True); continue
    text=open(csf,encoding='utf-8',errors='replace').read()
    types=sorted(set(r[1] for r in rows[s:s+cnt]))
    targets={}
    for t in types: targets.setdefault(t.split('.')[-1],[]).append(t)
    found=extract(text,targets)
    percls={}
    for full,bodies in found.items():
        ic=sum(b.count('NoteDecompilerIssue') for b in bodies)
        percls[full]=ic
        with open('mech_src/'+full.replace('/','_')+'.cs','w',encoding='utf-8') as f:
            f.write('\n\n'.join(bodies)+'\n\n')
    issues=text.count('NoteDecompilerIssue')
    summary[k]['issues_in_decompiled']=issues
    summary[k]['per_class_issues']=percls
    summary[k]['types_extracted']=len(found)
    print(json.dumps({'cluster':k,'start':s,'issues':issues,'types_extracted':len(found),
                      'decomp_line':tail},ensure_ascii=False),flush=True)
json.dump(summary,open('mech_summary.json','w'),ensure_ascii=False,indent=1)
print('done. mech_src files:',len(os.listdir('mech_src')))
