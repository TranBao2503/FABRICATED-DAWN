using UnityEngine.UIElements;
namespace FabricatedDawn.CaseFile {
 public sealed partial class CaseFileAdventureUI {
  void ChapterChoice(AdventureHotspot h){
   var panel=screen.Q<VisualElement>("fd-context-choices");
   if(panel==null){panel=new VisualElement{name="fd-context-choices"};panel.AddToClassList("fd-context-choices");screen.Add(panel);}
   var button=Button(panel,h.label,()=>Interact(h.id),"fd-nav-button");button.name=h.id;
  }
 }
}
