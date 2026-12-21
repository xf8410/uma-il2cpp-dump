#!/usr/bin/env python3
"""批量还原机制类簇：Cpp2IL → csdecomp → 按命名空间+类名抽取源码 → 统计 issue。
用法: source env.sh; python3 mech_clusters.py; python3 drive_mech.py
产物: out_m{k}/、mech_src/<命名空间.类名>.cs、mech_summary.json"""
import json,os,re,subprocess,gzip
WORK=os.environ['WORK']; C2=os.environ['C2IL']; CS=os.environ['CSDECOMP']
SO=os.environ['SO']; META=os.environ['META']; MAP=os.environ['MAP']
clusters=json.load(open('mech_clusters.json'))
rows=[l.rstrip('\n').split('\t') for l in gzip.open(MAP,'rt',encoding='utf-8',errors='replace') if l.strip()]
rows=[r for r in rows if len(r)>=3]
os.makedirs('mech_src',exist_ok=True)
base=dict(os.environ,DOTNET_gcServer='0',CPP2IL_FILL_THREADS='4',CPP2IL_MAX_METHOD_BYTES='8000',
          CPP2IL_ONLY_ASSEMBLIES='umamusume',CPP2IL_TRACE_IDISP='1')
NS=re.compile(r'^namespace\s+([\w\.]+)')
def extract(text, targets):
    """targets: {simple_name: [full_names]}；按最近 namespace 行消歧，大括号平衡截取。"""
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
summary=[]
for k,(s,cnt) in enumerate(clusters):
    d=f'out_m{k}';os.makedirs(d,exist_ok=True)
    e=dict(base,CPP2IL_START_INDEX=str(s),CPP2IL_COUNT=str(cnt))
    with open(f'{d}/cpp.log','w') as f:
        subprocess.run(['dotnet',C2,'--force-binary-path',SO,'--force-metadata-path',META,
            '--force-unity-version','2022.3.40','--output-as','dll_il_recovery','--output-to',d,
            '--low-memory-mode'],cwd=d,env=e,stdout=f,stderr=subprocess.STDOUT,timeout=900)
    log=open(f'{d}/cpp.log',encoding='utf-8',errors='replace').read()
    prog=re.findall(r'\[Progress\] (\d+)/(\d+) methods.*successful=(\d+)',log)
    filled,total,succ=prog[-1] if prog else ('0','0','0')
    skips=re.findall(r'\[SkipMethod\] (\S+):',log); toobig=re.findall(r'Method (\S+) is too big',log)
    exc_ok=len(re.findall(r'excise .*: ok',log)); exc_bad=len(re.findall(r'merge phis not dead',log))
    subprocess.run(['dotnet',CS,f'{d}/umamusume.dll',f'{d}/cs'],stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL,timeout=900)
    csf=f'{d}/cs/umamusume.cs'
    text=open(csf,encoding='utf-8',errors='replace').read() if os.path.exists(csf) else ''
    issues=text.count('NoteDecompilerIssue')
    types=sorted(set(r[1] for r in rows[s:s+cnt]))
    targets={}
    for t in types: targets.setdefault(t.split('.')[-1],[]).append(t)
    found=extract(text,targets)
    percls={}
    for full,bodies in found.items():
        ic=sum(b.count('NoteDecompilerIssue') for b in bodies)
        percls[full]=ic
        with open('mech_src/'+full.replace('/','_')+'.cs','a',encoding='utf-8') as f:
            f.write('\n\n'.join(bodies)+'\n\n')
    st={'cluster':k,'start':s,'count':cnt,'filled':int(filled),'successful':int(succ),
        'skip_errors':len(skips),'too_big':len(toobig),'idisp_excise_ok':exc_ok,
        'idisp_merge_phis_bad':exc_bad,'issues_in_decompiled':issues,'types':len(types),
        'per_class_issues':percls}
    summary.append(st)
    print(json.dumps({x:st[x] for x in ['cluster','start','count','successful','skip_errors','too_big','idisp_excise_ok','idisp_merge_phis_bad','issues_in_decompiled']},ensure_ascii=False),flush=True)
json.dump(summary,open('mech_summary.json','w'),ensure_ascii=False,indent=1)
print('TOTAL successful',sum(x['successful'] for x in summary),
      'issues',sum(x['issues_in_decompiled'] for x in summary),
      'skipErr',sum(x['skip_errors'] for x in summary),'tooBig',sum(x['too_big'] for x in summary))
