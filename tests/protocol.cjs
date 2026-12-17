const http = require('node:http'), crypto = require('node:crypto'), {spawn} = require('node:child_process'), path = require('node:path');
const server = http.createServer();
const timeout = setTimeout(() => { console.error('Timed out'); process.exit(1); }, 15000);
let child;
function frame(obj) { const data=Buffer.from(JSON.stringify(obj)), h=Buffer.alloc(data.length<126?2:4); h[0]=0x81; if(data.length<126) h[1]=data.length; else {h[1]=126;h.writeUInt16BE(data.length,2);} return Buffer.concat([h,data]); }
server.on('upgrade',(req,socket)=>{
 const accept=crypto.createHash('sha1').update(req.headers['sec-websocket-key']+'258EAFA5-E914-47DA-95CA-C5AB0DC85B11').digest('base64');
 socket.write('HTTP/1.1 101 Switching Protocols\r\nUpgrade: websocket\r\nConnection: Upgrade\r\nSec-WebSocket-Accept: '+accept+'\r\n\r\n');
 let buffer=Buffer.alloc(0), step=0;
 socket.on('data',data=>{buffer=Buffer.concat([buffer,data]);while(buffer.length>=2){
  let len=buffer[1]&127, off=2; if(len===126){if(buffer.length<4)return;len=buffer.readUInt16BE(2);off=4;} if(len===127)throw Error('unexpected large frame');
  const masked=buffer[1]&128; if(buffer.length<off+(masked?4:0)+len)return; const key=buffer.subarray(off,off+4); if(masked)off+=4;
  const body=Buffer.from(buffer.subarray(off,off+len));buffer=buffer.subarray(off+len);if(masked)for(let i=0;i<body.length;i++)body[i]^=key[i%4];
  const msg=JSON.parse(body.toString());
  if(step===0&&msg.event==='registerPlugin'){step++;socket.write(frame({event:'keyUp',context:'test',action:'com.local.mediacontrol.unknown'}));}
  else if(step===1&&msg.event==='showAlert'&&msg.context==='test'){console.log('PASS: registration, Windows media manager, unknown action alert');clearTimeout(timeout);socket.destroy();child.kill();server.close();}
 }});
});
server.listen(0,'127.0.0.1',()=>{child=spawn(path.resolve(__dirname,'../plugin/com.local.mediacontrol.sdPlugin/MediaControl.exe'),['-port',String(server.address().port),'-pluginUUID','test','-registerEvent','registerPlugin']);});
