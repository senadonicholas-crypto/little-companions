import {Application,Graphics} from 'pixi.js'
declare global {interface Window {__TAURI__?:{core:{invoke:(cmd:string,args?:object)=>Promise<void>}}}}
const invoke=window.__TAURI__?.core.invoke
async function start(){
 const app=new Application()
 await app.init({width:324,height:58,backgroundAlpha:0,autoStart:false,autoDensity:true,resolution:devicePixelRatio,preference:'webgl'})
 document.body.append(app.canvas)
 const bodies=[0xffae38,0x18aa98,0x7765cc].map(color=>{
   const g=new Graphics().rect(0,0,42,42).fill(0xffffff)
   g.tint=color;g.eventMode='static';g.cursor='pointer'
   g.on('pointerdown',e=>{if(e.button===0){g.tint=g.tint===color?0xffffff:color;app.render()}})
   return app.stage.addChild(g)
 })
 let frame=0, moving=true, dirty=true
 window.addEventListener('resize',()=>{dirty=true})
 window.addEventListener('keydown',e=>{
   if(e.key==='Escape')void invoke?.('quit')
   if(e.code==='Space'&&!e.repeat)moving=!moving
 })
 window.addEventListener('contextmenu',e=>{e.preventDefault();void invoke?.('quit')})
 async function tick(){
   if(moving||dirty){
     if(dirty)app.renderer.resize(324,58,devicePixelRatio)
     const xs=bodies.map((_,i)=>24+108*i+Math.trunc(15*Math.sin(frame*.08+i)))
     await invoke?.('clip',{xs})
     bodies.forEach((g,i)=>g.position.set(xs[i],16))
     app.render();frame++;dirty=false
   }
   setTimeout(tick,moving?33:100)
 }
 await tick()
}
start().catch(console.error)
