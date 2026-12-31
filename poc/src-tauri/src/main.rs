#![windows_subsystem = "windows"]
use tauri::{Manager, PhysicalPosition, WebviewWindow};

#[link(name="gdi32")]
extern "system" {
 fn CreateRectRgn(l:i32,t:i32,r:i32,b:i32)->isize;
 fn CombineRgn(dst:isize,a:isize,b:isize,mode:i32)->i32;
 fn DeleteObject(obj:isize)->i32;
}
#[link(name="user32")]
extern "system" {fn SetWindowRgn(hwnd:isize,rgn:isize,paint:i32)->i32;}

#[tauri::command]
fn clip(window:WebviewWindow,xs:[i32;3])->Result<(),String>{
 let scale=window.scale_factor().map_err(|e|e.to_string())?;
 let hwnd=window.hwnd().map_err(|e|e.to_string())?.0 as isize;
 let px=|v:i32| (v as f64*scale).round() as i32;
 if xs.iter().any(|x| !(0..=282).contains(x)){return Err("Posição inválida".into())}
 unsafe{
  let mask=CreateRectRgn(0,0,0,0);
  if mask==0{return Err("Sem região".into())}
  for x in xs {
   let part=CreateRectRgn(px(x),px(16),px(x+42),px(58));
   let ok=part!=0 && CombineRgn(mask,mask,part,2)!=0;
   if part!=0{DeleteObject(part);}
   if !ok{DeleteObject(mask);return Err("Falha ao unir regiões".into())}
  }
  // Em caso de sucesso, o Windows assume a propriedade da região.
  if SetWindowRgn(hwnd,mask,1)==0{DeleteObject(mask);return Err("Falha no recorte".into())}
 }
 if !window.is_visible().map_err(|e|e.to_string())?{window.show().map_err(|e|e.to_string())?;}
 Ok(())
}

fn place(w:&WebviewWindow)->tauri::Result<()> {
 if let Some(m)=w.primary_monitor()? {
  let a=m.work_area();
  let size=w.outer_size()?;
  w.set_position(PhysicalPosition::new(a.position.x+(a.size.width.saturating_sub(size.width)/2) as i32,
     a.position.y+a.size.height.saturating_sub(size.height) as i32))?;
 }
 Ok(())
}
#[tauri::command]
fn quit(app:tauri::AppHandle){app.exit(0)}
fn main(){
 tauri::Builder::default().setup(|app|{
  let w=app.get_webview_window("main").unwrap();
  place(&w)?;
  let copy=w.clone();
  w.on_window_event(move |e|if matches!(e,tauri::WindowEvent::ScaleFactorChanged{..}|tauri::WindowEvent::Resized(_)){let _=place(&copy);});
  Ok(())
 }).invoke_handler(tauri::generate_handler![clip,quit])
 .run(tauri::generate_context!()).expect("Erro ao iniciar LC.00C");
}
