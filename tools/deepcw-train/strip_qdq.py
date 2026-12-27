# CWK Core, strada 4: dal modello DeepCW quantizzato (int8, QDQ) a un modello float addestrabile.
# Uso: python strip_qdq.py model_narrow.onnx float.onnx   (poi torch_convert.load('float.onnx'))
import sys, onnx, numpy as np
from onnx import numpy_helper
src, dst = sys.argv[1], sys.argv[2]
m = onnx.load(src); g = m.graph
init = {t.name: numpy_helper.to_array(t) for t in g.initializer}
rename, keep, newinit = {}, [], []
for n in g.node:
    if n.op_type == 'QuantizeLinear':
        rename[n.output[0]] = n.input[0]; continue
    if n.op_type == 'DequantizeLinear':
        if n.input[0] in init:   # pesi int8 -> float
            w = init[n.input[0]].astype(np.float32); sc = init[n.input[1]]; zp = init[n.input[2]].astype(np.float32)
            if sc.ndim == 1 and w.ndim > 1:
                sc = sc.reshape([-1] + [1] * (w.ndim - 1)); zp = zp.reshape([-1] + [1] * (w.ndim - 1))
            newinit.append(numpy_helper.from_array(((w - zp) * sc).astype(np.float32), n.output[0]))
        else:                    # quantizzazione degli ingressi: si toglie
            rename[n.output[0]] = rename.get(n.input[0], n.input[0])
        continue
    keep.append(n)
for n in keep:
    for i, x in enumerate(n.input):
        if x in rename: n.input[i] = rename[x]
    if n.op_type == 'Reshape':
        for a in n.attribute:
            if a.name == 'allowzero': a.i = 0
del g.node[:]; g.node.extend(keep); g.initializer.extend(newinit)
onnx.save(m, dst)
