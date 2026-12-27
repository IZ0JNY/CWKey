# CWK Core, strada 4: modello DeepCW float -> PyTorch (onnx2torch, con ScatterND e Split dell opset 18).
import onnx, numpy as np, onnxruntime as ort, torch
from onnx2torch import convert
from onnx2torch.node_converters.registry import add_converter
from onnx2torch.utils.common import OnnxToTorchModule, OperationConverterResult, onnx_mapping_from_node
class ScatterND(torch.nn.Module, OnnxToTorchModule):
    def forward(self, data, indices, updates):
        out = data.clone()
        idx = indices.long()
        k = idx.shape[-1]
        flat = idx.reshape(-1, k)
        upd = updates.reshape((flat.shape[0],) + tuple(data.shape[k:]))
        out[tuple(flat[:, i] for i in range(k))] = upd
        return out
@add_converter(operation_type='ScatterND', version=18)
def _conv(node, graph):
    return OperationConverterResult(torch_module=ScatterND(), onnx_mapping=onnx_mapping_from_node(node))
def load(path='float.onnx'):
    m=onnx.load(path)
    return convert(m)

class Split18(torch.nn.Module, OnnxToTorchModule):
    def __init__(self, n, axis): super().__init__(); self.n=n; self.axis=axis
    def forward(self, x, split=None):
        if split is not None: return tuple(torch.split(x, split.tolist(), dim=self.axis))
        return tuple(torch.chunk(x, self.n, dim=self.axis))
@add_converter(operation_type='Split', version=18)
def _split(node, graph):
    a=node.attributes
    return OperationConverterResult(torch_module=Split18(a.get('num_outputs', len(node.output_values)), a.get('axis',0)), onnx_mapping=onnx_mapping_from_node(node))

import onnx2torch.node_converters.registry as _r
_orig=_r.get_converter
def _get(domain, operation_type, version):
    try: return _orig(domain=domain, operation_type=operation_type, version=version)
    except NotImplementedError:
        vs=sorted([d.version for d in _r._CONVERTER_REGISTRY if d.domain==domain and d.operation_type==operation_type and d.version<=version])
        if not vs: raise
        return _r._CONVERTER_REGISTRY[_r.OperationDescription(domain=domain, operation_type=operation_type, version=vs[-1])]
import onnx2torch.converter as _c
_c.get_converter=_get
