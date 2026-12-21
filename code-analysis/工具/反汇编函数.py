#!/usr/bin/env python3
# 用法：
#   python3 反汇编函数.py 0x1A61104 0x40
#   python3 反汇编函数.py --class sc_net_work --method CloseServer
# 依赖：binutils 的 objdump（aarch64）；脚本自己定位 原始输出/libil2cpp.so 与 script.json
"""按 RVA 或 类名+方法名 反汇编 libil2cpp.so 中的单个函数。

用法：
  python3 反汇编函数.py 0x1A61104 0x40
  python3 反汇编函数.py --class sc_net_work --method CloseServer

依赖：支持 AArch64 的 binutils objdump。
"""
import sys, os, json, subprocess, re

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
SO = os.path.join(ROOT, '原始输出', 'libil2cpp.so')
SCRIPT = os.path.join(ROOT, '原始输出', 'script.json')

def disasm(addr, size=None):
    if size is None:
        size = 0x80
    start = addr
    end = addr + size
    cmd = ['objdump', '-d', f'--start-address={start}', f'--stop-address={end}', SO]
    out = subprocess.run(cmd, capture_output=True, text=True).stdout
    # drop header lines
    lines = [l.strip('\n') for l in out.splitlines() if re.match(r'^\s*[0-9a-f]+:', l)]
    return '\n'.join(lines)

def find_method(cls, meth):
    data = json.load(open(SCRIPT, encoding='utf-8'))
    for sm in data.get('ScriptMethod', []):
        name = sm.get('Name', '')
        if name.startswith(cls + '$$' + meth):
            return sm
    return None

if __name__ == '__main__':
    if len(sys.argv) < 2:
        print(__doc__)
        sys.exit(1)
    if sys.argv[1] in ('-h', '--help'):
        print(__doc__); sys.exit(0)
    if len(sys.argv) >= 4 and sys.argv[1] == '--class' and sys.argv[3] == '--method':
        cls, meth = sys.argv[2], sys.argv[4]
        sm = find_method(cls, meth)
        if not sm:
            print('not found in script.json:', cls, meth); sys.exit(1)
        print('//', sm['Name'])
        print('//', sm.get('Signature', ''))
        print('// RVA =', hex(sm['Address']))
        print(disasm(sm['Address'], 0x60))
    else:
        addr = int(sys.argv[1], 0)
        size = int(sys.argv[2], 0) if len(sys.argv) > 2 else 0x80
        print(disasm(addr, size))
