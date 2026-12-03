using System;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.EnhancedTouch;
public static class InputSmoke {
 static void Check(bool value,string label) { if(!value)throw new Exception(label);Debug.Log("INPUT_PASS: "+label); }
 public static void Run() {
  if(!System.IO.File.Exists(System.IO.Path.Combine(Application.dataPath,"../.input-smoke-project"))) throw new Exception("Run only in the isolated input smoke project.");
  try {
   InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
   var manager=typeof(InputSystem).GetField("s_Manager",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
   manager.GetType().GetProperty("runPlayerUpdatesInEditMode").SetValue(manager,true);
   if(!EnhancedTouchSupport.enabled) typeof(GameInput).GetMethod("Initialize",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
   var keyboard=InputSystem.AddDevice<Keyboard>();var mouse=InputSystem.AddDevice<Mouse>();var screen=InputSystem.AddDevice<Touchscreen>();
   InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W,Key.F,Key.LeftShift,Key.Digit1,Key.Numpad1));InputSystem.Update();
   Check(GameInput.GetKey(Key.W)&&GameInput.GetKeyDown(Key.F)&&GameInput.GetKey(Key.LeftShift),"movement, naming and modifier keys");
   Check(GameInput.GetKeyDown(Key.Digit1)&&GameInput.GetKeyDown(Key.Numpad1),"both answer key groups");
   InputSystem.QueueStateEvent(keyboard,new KeyboardState());InputSystem.Update();Check(!GameInput.GetKey(Key.W)&&!GameInput.GetKeyDown(Key.F),"key release");
   InputSystem.QueueStateEvent(mouse,new MouseState {position=new Vector2(321,123),delta=new Vector2(20,-10)}.WithButton(MouseButton.Left));InputSystem.Update();
   Check(GameInput.GetMouseButtonDown(0)&&GameInput.GetMouseButton(0),"mouse press");Check(GameInput.mousePosition==new Vector2(321,123)&&GameInput.MouseDelta==new Vector2(2,-1),"pointer position and retained look sensitivity");
   InputSystem.QueueStateEvent(mouse,new MouseState());InputSystem.Update();Check(GameInput.GetMouseButtonUp(0),"mouse release");
   InputSystem.QueueStateEvent(screen,new TouchState {touchId=7,phase=UnityEngine.InputSystem.TouchPhase.Began,position=new Vector2(100,200)});InputSystem.Update();
   Check(GameInput.touchCount==1,"touch begins");var touch=GameInput.GetTouch(0);Check(touch.fingerId==7&&touch.position==new Vector2(100,200)&&touch.phase==UnityEngine.TouchPhase.Began,"stable touch id, position and began phase");
   InputSystem.QueueStateEvent(screen,new TouchState {touchId=7,phase=UnityEngine.InputSystem.TouchPhase.Canceled,position=new Vector2(100,200)});InputSystem.Update();
   Check(GameInput.touchCount==1&&GameInput.GetTouch(0).phase==UnityEngine.TouchPhase.Canceled,"canceled contact reaches gesture cleanup");
   InputSystem.Update();Check(GameInput.touchCount==0,"completed contact is removed");
   InputSystem.QueueStateEvent(screen,new TouchState {touchId=8,phase=UnityEngine.InputSystem.TouchPhase.Began,position=new Vector2(20,30)});
   InputSystem.QueueStateEvent(screen,new TouchState {touchId=9,phase=UnityEngine.InputSystem.TouchPhase.Began,position=new Vector2(200,300)});InputSystem.Update();
   Check(GameInput.touchCount==2,"simultaneous movement/look contacts");
   InputSystem.QueueStateEvent(screen,new TouchState {touchId=8,phase=UnityEngine.InputSystem.TouchPhase.Moved,position=new Vector2(30,40)});InputSystem.Update();
   bool moved=false;for(int i=0;i<GameInput.touchCount;i++){var contact=GameInput.GetTouch(i);if(contact.fingerId==8)moved=contact.phase==UnityEngine.TouchPhase.Moved&&contact.deltaPosition==new Vector2(10,10);}
   Check(moved,"touch motion retains identity and delta");
   InputSystem.QueueStateEvent(screen,new TouchState {touchId=8,phase=UnityEngine.InputSystem.TouchPhase.Ended,position=new Vector2(30,40)});InputSystem.Update();
   bool ended=false;for(int i=0;i<GameInput.touchCount;i++){var contact=GameInput.GetTouch(i);if(contact.fingerId==8)ended=contact.phase==UnityEngine.TouchPhase.Ended;}
   Check(ended,"release reaches naming/gesture handling");
   InputSystem.Update();Check(GameInput.touchCount==1&&GameInput.GetTouch(0).fingerId==9,"one contact remains after the other ends");
   InputSystem.RemoveDevice(keyboard);InputSystem.RemoveDevice(mouse);InputSystem.RemoveDevice(screen);
   Check(!GameInput.GetKey(Key.W)&&!GameInput.GetMouseButton(0),"absent devices are safe");
   typeof(GameInput).GetMethod("Initialize",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
   typeof(GameInput).GetMethod("Reset",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);Check(!EnhancedTouchSupport.enabled,"touch ownership cleanup");
   Debug.Log("INPUT_SMOKE_PASS");EditorApplication.Exit(0);
  }catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
 }
}