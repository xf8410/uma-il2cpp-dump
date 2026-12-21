#!/usr/bin/env python3
"""统计反编译产物里的 NoteDecompilerIssue，按消息种类/方法归类；抽出指定方法体。"""
import os, re, sys, json, collections

src, out = sys.argv[1], sys.argv[2]
os.makedirs(out, exist_ok=True)
attr = re.compile(r'NoteDecompilerIssue\s*\(\s*"((?:[^"\\]|\\.)*)"')
meth = re.compile(r'^\s*(?:\[[^\]]*\]\s*)*(?:public|private|internal|protected|static|virtual|override|sealed|abstract|extern|unsafe|new|\s)*[\w<>\[\],\.\?]+\s+([\w\.]+)\s*\(')
by_msg = collections.Counter()
by_method = collections.Counter()
detail = []
files = 0
for root, _, fs in os.walk(src):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        files += 1
        p = os.path.join(root, f)
        lines = open(p, encoding='utf-8', errors='replace').read().split('\n')
        pending = []
        for i, l in enumerate(lines):
            for m in attr.finditer(l):
                msg = m.group(1)
                by_msg[msg] += 1
                pending.append((msg, i))
            if pending:
                mm = meth.match(l)
                if mm and 'NoteDecompilerIssue' not in l:
                    name = mm.group(1)
                    for msg, ln in pending:
                        by_method[name] += 1
                        detail.append({'file': os.path.relpath(p, src), 'method': name, 'line': ln + 1, 'issue': msg})
                    pending = []
        for msg, ln in pending:
            detail.append({'file': os.path.relpath(p, src), 'method': '(未归属)', 'line': ln + 1, 'issue': msg})

total = sum(by_msg.values())
summary = {'cs_files': files, 'total_issues': total,
           'by_message': dict(by_msg.most_common()),
           'by_method_top40': dict(by_method.most_common(40)),
           'methods_with_issues': len(by_method)}
json.dump(summary, open(os.path.join(out, 'issue_baseline.json'), 'w'), ensure_ascii=False, indent=1)
json.dump(detail, open(os.path.join(out, 'issue_detail.json'), 'w'), ensure_ascii=False, indent=1)

md = ['# rt54 反编译 issue 基线（自动生成）', '',
      f'- 反编译 .cs 文件数：{files}', f'- issue 总数：**{total}**', f'- 涉及方法数：{len(by_method)}', '',
      '## 按消息种类', '', '| 消息 | 次数 |', '|---|---|']
for k, v in by_msg.most_common():
    md.append(f'| `{k}` | {v} |')
md += ['', '## 按方法（前 40）', '', '| 方法 | issue 数 |', '|---|---|']
for k, v in by_method.most_common(40):
    md.append(f'| `{k}` | {v} |')
open(os.path.join(out, 'issue_baseline.md'), 'w').write('\n'.join(md) + '\n')

# 抽出目标方法体（含其上的 attribute）
targets = ['UnCompress', 'CreatePool', 'Compress', 'GetPosition']
for root, _, fs in os.walk(src):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(root, f)
        lines = open(p, encoding='utf-8', errors='replace').read().split('\n')
        for t in targets:
            for i, l in enumerate(lines):
                if re.search(r'\b' + t + r'\s*\(', l) and ('public' in l or 'private' in l or 'internal' in l or 'static' in l):
                    s = i
                    while s > 0 and (lines[s - 1].strip().startswith('[') or not lines[s - 1].strip()):
                        s -= 1
                    depth = 0; started = False; e = i
                    for j in range(i, min(len(lines), i + 400)):
                        depth += lines[j].count('{') - lines[j].count('}')
                        if '{' in lines[j]:
                            started = True
                        if started and depth <= 0:
                            e = j; break
                    open(os.path.join(out, f'method_{t}.cs'), 'w').write('\n'.join(lines[s:e + 1]) + '\n')
                    break
print(json.dumps(summary, ensure_ascii=False)[:1500])
