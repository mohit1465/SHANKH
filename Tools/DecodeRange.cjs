const d=require('../Builds/Work/package/meshopt_decoder.js'),fs=require('fs')
d.ready.then(()=>{
 for(let i=204;i<=226;i++){
 if(i===214||i===215)continue
 
 const path='Builds/Work/'+i,b=fs.readFileSync(path+'.glb'),off=b.readUInt32LE(12)+20,j=JSON.parse(b.toString('utf8',20,off)),src=b.subarray(off+8),dst=Buffer.alloc(j.buffers[1].byteLength)
 for(let v of j.bufferViews){
 const e=v.extensions?.EXT_meshopt_compression
 if(e)d.decodeGltfBuffer(dst.subarray(v.byteOffset||0,(v.byteOffset||0)+v.byteLength),e.count,e.byteStride,src.subarray(e.byteOffset||0,(e.byteOffset||0)+e.byteLength),e.mode,e.filter)
 else v.byteOffset=(v.byteOffset||0)+dst.length
 }
 j.buffers=[{uri:i+'.bin'}];fs.writeFileSync(path+'.bin',Buffer.concat([dst,src]));fs.writeFileSync(path+'.gltf',JSON.stringify(j))
 }
})
