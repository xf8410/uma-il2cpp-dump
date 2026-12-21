#!/usr/bin/env python3
"""从方法索引算出机制类（StandaloneSimulator.* + Gallop 比赛/技能核心类）的连续区间簇。
用法: source env.sh; python3 mech_clusters.py  → 生成 mech_clusters.json"""
import gzip,json,os
MAP=os.environ.get('MAP','map.tsv.gz')
rows=[l.rstrip('\n').split('\t') for l in gzip.open(MAP,'rt',encoding='utf-8',errors='replace') if l.strip()]
rows=[r for r in rows if len(r)>=3]
CORE={'Gallop.RaceManager','Gallop.HorseRaceInfo','Gallop.RaceUtil','Gallop.MasterRaceDatabase',
      'Gallop.HorseRaceAIBase','Gallop.RaceModelController','Gallop.SkillManager','Gallop.CourseSetInfoShared'}
def want(t): return t.startswith('StandaloneSimulator.') or t in CORE or 'SkillTrigger' in t or 'SkillCheck' in t
idx=[i for i,r in enumerate(rows) if want(r[1])]
clusters=[]
for i in idx:
    if clusters and i-clusters[-1][1]<=400: clusters[-1][1]=i
    else: clusters.append([i,i])
out=[[s,e-s+1] for s,e in clusters]
json.dump(out,open('mech_clusters.json','w'))
print('目标方法',len(idx),'簇',len(out))
for s,e in clusters: print(f'  {s}..{e} ({e-s+1})')
