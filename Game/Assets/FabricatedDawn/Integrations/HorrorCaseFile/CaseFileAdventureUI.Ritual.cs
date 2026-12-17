using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace FabricatedDawn.CaseFile
{
    public enum RitualPovPhase { None, Waiting, Touched, Walking, Choice, Reacting, Returning, Reveal, Lights, Apparition, Escape, UnfamiliarBack, Vanish }

    public sealed partial class CaseFileAdventureUI
    {
        RitualPovPhase ritualPhase;
        AdventureSession ritualSession;
        int ritualRound=1,ritualKnownProgress=-1;
        float ritualElapsed,ritualWaitCooldown,ritualMotionTime;
        bool ritualPhaseStarted,ritualSecondStep,ritualCommitting,ritualDeclined;
        VisualElement ritualWorld,ritualTarget,ritualFlash,ritualFriends;
        Label ritualStatus;
        Button ritualTapButton,ritualWaitButton;
        public RitualPovPhase RitualPhase=>ritualPhase;
        public int RitualRound=>ritualRound;
        public float RitualPhaseSeconds=>ritualElapsed;
        public Vector2 RitualPan {get;private set;}
        public float RitualZoom {get;private set;}
        bool HasRitualPov=>campaign!=null&&session!=null&&session.CurrentRoom.id=="DEMO_LIVING"&&
            session.Story.State.solvedPuzzles.Contains("DEMO_GAME_START")&&
            session.Story.State.completedEvents.Contains("dialogue:DEMO_GAME_DIALOGUE");
        // The threshold repeat has been retired; the ghost is shown only within this POV.
        bool RitualBlocksApparition=>HasRitualPov;
        int RitualProgress()
        {
            int count=0;
            for(int n=1;n<=4;n++){if(!session.Story.State.solvedPuzzles.Contains("DEMO_CORNER_"+n))break;count++;}
            return count;
        }
        bool BlockRitualInput(string id)
        {
            if(!HasRitualPov||ritualCommitting)return false;
            if(id.StartsWith("DEMO_CORNER_HOTSPOT_",StringComparison.Ordinal))return true;
            if(id=="RUSH_STRANGER")return true;
            return id=="DEMO_RUN"&&(ritualPhase!=RitualPovPhase.Escape||!session.Story.State.completedEvents.Contains("interaction:RUSH_STRANGER"));
        }
        void ResetRitualPov()
        {
            ritualPhase=RitualPovPhase.None;ritualSession=null;ritualKnownProgress=-1;ritualDeclined=false;
            ritualWorld=null;ritualTarget=null;ritualFlash=null;ritualStatus=null;
        }
        void EnsureRitualState()
        {
            int progress=RitualProgress();
            if(ritualSession==session&&ritualKnownProgress==progress&&ritualPhase!=RitualPovPhase.None)return;
            ritualSession=session;ritualKnownProgress=progress;ritualRound=Mathf.Min(progress+1,4);
            if(progress==4)RitualPhaseTo(session.Story.State.completedEvents.Contains("interaction:RUSH_STRANGER")?RitualPovPhase.Escape:RitualPovPhase.Reveal);
            else RitualPhaseTo(RitualPovPhase.Waiting);
        }
        bool BuildRitualPov(VisualElement stage,Sprite background)
        {
            if(!HasRitualPov){ResetRitualPov();return false;}
            EnsureRitualState();
            screen.AddToClassList("fd-ritual-mode");
            var objective=screen.Q<VisualElement>("objective");if(objective!=null)objective.style.display=DisplayStyle.None;
            stage.style.backgroundImage=StyleKeyword.None;
            var viewport=new VisualElement{name="fd-ritual-viewport",pickingMode=PickingMode.Ignore};
            viewport.AddToClassList("fd-ritual-viewport");stage.Add(viewport);
            ritualWorld=new VisualElement{name="fd-ritual-world",pickingMode=PickingMode.Ignore};
            ritualWorld.AddToClassList("fd-ritual-world");
            if(background!=null)ritualWorld.style.backgroundImage=new StyleBackground(background);
            viewport.Add(ritualWorld);
            // Approved flat sprites, viewed from Nam's first-person position. No third-person Nam.
            var artwork=RitualArtwork(ritualRound);
            ritualTarget=artwork!=null?new VisualElement():ritualRound==4?(VisualElement)new ShadowFigureElement():new StickFigureElement(new[]{"Bia","Băng","Bảo"}[ritualRound-1]);
            ritualTarget.name="fd-ritual-shoulder";ritualTarget.pickingMode=PickingMode.Ignore;
            ritualTarget.AddToClassList("fd-ritual-target");
            if(artwork!=null){
                ritualTarget.style.backgroundImage=new StyleBackground(artwork);
                ritualTarget.AddToClassList(ritualRound==4?"fd-ritual-ghost-art":"fd-ritual-character-art");
                ritualTarget.style.left=Length.Percent(TargetX()*100-(ritualRound==4?15:22.5f));
            } else ritualTarget.style.left=Length.Percent(TargetX()*100-12);
            ritualWorld.Add(ritualTarget);
            ritualFriends=new VisualElement{pickingMode=PickingMode.Ignore};
            ritualFriends.style.position=Position.Absolute;ritualFriends.style.left=0;ritualFriends.style.top=0;ritualFriends.style.right=0;ritualFriends.style.bottom=0;
            ritualWorld.Add(ritualFriends);
            if(ritualRound==4&&characterLibrary!=null)for(int n=0;n<3;n++){
                var art=characterLibrary.Find(new[]{"Bia","Băng","Bảo"}[n]);if(art==null)continue;
                var friend=new VisualElement{pickingMode=PickingMode.Ignore};friend.AddToClassList("fd-scene-image");
                friend.style.backgroundImage=new StyleBackground(art.startled);friend.style.left=Length.Percent(n==0?22:n==1?42:54);
                friend.style.top=Length.Percent(24);friend.style.width=Length.Percent(19);friend.style.height=Length.Percent(42);ritualFriends.Add(friend);
            }
            AddSceneLighting(viewport,background);
            var darkness=new VisualElement{pickingMode=PickingMode.Ignore};darkness.AddToClassList("fd-ritual-darkness");viewport.Add(darkness);
            ritualFlash=new VisualElement{pickingMode=PickingMode.Ignore};ritualFlash.AddToClassList("fd-ritual-light-flash");viewport.Add(ritualFlash);
            var controls=new VisualElement{name="fd-ritual-controls"};controls.AddToClassList("fd-ritual-controls");screen.Add(controls);
            ritualStatus=Text(controls,"","fd-ritual-status");ritualStatus.name="fd-ritual-status";
            var choices=new VisualElement();choices.AddToClassList("fd-ritual-choices");controls.Add(choices);
            ritualTapButton=Button(choices,"Vỗ vai",TapRitualShoulder,"fd-nav-button");
            ritualTapButton.name="fd-ritual-slap";ritualTapButton.AddToClassList("fd-ritual-choice");
            ritualWaitButton=Button(choices,"Không vỗ",WaitRitualTurn,"fd-nav-button");
            ritualWaitButton.name="fd-ritual-wait";ritualWaitButton.AddToClassList("fd-ritual-choice");
            if(ritualPhase==RitualPovPhase.Escape){
                choices.style.display=DisplayStyle.None;
                var run=Button(controls,"Chạy ra cầu thang",()=>Interact("DEMO_RUN"),"fd-nav-button");run.name="DEMO_RUN";
            }
            var nav=new VisualElement();nav.AddToClassList("fd-nav");screen.Add(nav);
            Button(nav,"Tạm dừng",()=>Show(CaseFileScreen.Pause),"fd-nav-button");
            DrawRitualPov();return true;
        }
        void RitualPhaseTo(RitualPovPhase value)
        {
            ritualPhase=value;ritualElapsed=0;ritualPhaseStarted=false;ritualSecondStep=false;
        }
        void UpdateRitualPov()
        {
            if(!HasRitualPov||CurrentScreen!=CaseFileScreen.Hud||paused||overlay!=null||session.ActiveDialogue!=null||ritualWorld==null)return;
            if(!ritualPhaseStarted){
                ritualPhaseStarted=true;
                if(ritualPhase==RitualPovPhase.Waiting)RitualSound("footsteps",ritualRound%2==0?-.35f:.35f);
                if(ritualPhase==RitualPovPhase.Touched)RitualSound("shoulder-tap",.25f);
                if(ritualPhase==RitualPovPhase.Walking)RitualSound("footsteps",0);
                if(ritualPhase==RitualPovPhase.Reveal)Sound("stranger");
            }
            ritualElapsed+=Time.unscaledDeltaTime;ritualMotionTime+=Time.unscaledDeltaTime;
            ritualWaitCooldown=Mathf.Max(0,ritualWaitCooldown-Time.unscaledDeltaTime);
            switch(ritualPhase)
            {
                case RitualPovPhase.Waiting:if(ritualElapsed>=1.05f)RitualPhaseTo(RitualPovPhase.Touched);break;
                case RitualPovPhase.Touched:if(ritualElapsed>=.28f)RitualPhaseTo(RitualPovPhase.Walking);break;
                case RitualPovPhase.Walking:
                    if(!ritualSecondStep&&ritualElapsed>.72f){ritualSecondStep=true;RitualSound("footsteps",0);}
                    if(ritualElapsed>=1.55f)RitualPhaseTo(RitualPovPhase.Choice);break;
                case RitualPovPhase.Reacting:
                    if(ritualElapsed>=.4f)RitualPhaseTo(RitualPovPhase.Returning);break;
                case RitualPovPhase.UnfamiliarBack:
                    if(ritualElapsed>=3f)RitualPhaseTo(RitualPovPhase.Reveal);break;
                case RitualPovPhase.Reveal:
                    if(ritualElapsed>=.7f)RitualPhaseTo(RitualPovPhase.Vanish);break;
                case RitualPovPhase.Vanish:
                    if(ritualElapsed>=.55f)FinishFifthPerson();break;
                case RitualPovPhase.Returning:
                    if(ritualElapsed>=.65f){ritualRound=Mathf.Min(ritualKnownProgress+1,4);RitualPhaseTo(RitualPovPhase.Waiting);Show(CaseFileScreen.Hud);}break;
                case RitualPovPhase.Lights:
                    if(ritualElapsed>=.95f){RitualPhaseTo(RitualPovPhase.Escape);Interact("DEMO_RUN");}break;
                case RitualPovPhase.Apparition:
                    if(!apparitionPlaying&&session.Story.State.completedEvents.Contains("interaction:RUSH_STRANGER")){RitualPhaseTo(RitualPovPhase.Escape);Show(CaseFileScreen.Hud);}break;
            }
            DrawRitualPov();
        }
        void RitualSound(string cue,float pan)
        {
            Sound(cue);if(audioPlayer!=null&&audioPlayer.EffectsSource!=null)audioPlayer.EffectsSource.panStereo=pan;
        }
        public void TapRitualShoulder()
        {
            if(!HasRitualPov||ritualPhase!=RitualPovPhase.Choice||ritualWaitCooldown>0||paused||overlay!=null)return;
            ritualDeclined=false;
            var id="DEMO_CORNER_HOTSPOT_"+ritualRound;
            ritualKnownProgress=ritualRound;
            RitualPhaseTo(ritualRound==4?RitualPovPhase.Reveal:RitualPovPhase.Reacting);
            ritualCommitting=true;
            try{Interact(id);}finally{ritualCommitting=false;}
        }
        public void WaitRitualTurn()
        {
            if(!HasRitualPov||ritualPhase!=RitualPovPhase.Choice||ritualWaitCooldown>0||paused||overlay!=null)return;
            if(ritualRound==4){
                // The final refusal is a distinct outcome, not a simulated shoulder tap.
                ritualDeclined=true;RitualPhaseTo(RitualPovPhase.UnfamiliarBack);Sound("back");DrawRitualPov();return;
            }
            ritualWaitCooldown=.7f;Sound("back");DrawRitualPov();
        }
        void FinishFifthPerson()
        {
            if(ritualDeclined){
                session.Story.RecordChoice("ritual:declined-fifth-shoulder");
                session.Story.SolvePuzzle("DEMO_CORNER_4");
            }
            // Keep the existing completion marker for old checkpoints, without showing the retired scare.
            session.Story.CompleteEvent("interaction:RUSH_STRANGER");
            ritualKnownProgress=4;RitualPhaseTo(RitualPovPhase.Lights);Save(false);
        }
        float TargetX()=>new[]{.46f,.59f,.48f,.57f}[Mathf.Clamp(ritualRound-1,0,3)];
        Vector3 WallPose(int round)=>new Vector3(round%2==0?.22f:.77f,.34f,2.6f);
        Vector3 TargetPose()=>new Vector3(TargetX(),.53f,1.7f);
        static Vector3 PovLerp(Vector3 from,Vector3 to,float t)=>Vector3.Lerp(from,to,Mathf.SmoothStep(0,1,Mathf.Clamp01(t)));
        void DrawRitualPov()
        {
            if(ritualWorld==null||ritualStatus==null)return;
            Vector3 pose=WallPose(ritualRound);
            float targetAlpha=0,flash=0;
            switch(ritualPhase)
            {
                case RitualPovPhase.Touched:pose.y+=Mathf.Sin(ritualElapsed*52)*.0015f;break;
                case RitualPovPhase.Walking:
                    float t=Mathf.Clamp01(ritualElapsed/1.55f);
                    pose=t<.35f?PovLerp(WallPose(ritualRound),new Vector3(.5f,.5f,1.03f),t/.35f):
                        PovLerp(new Vector3(.5f,.5f,1.03f),TargetPose(),(t-.35f)/.65f);
                    pose.y+=Mathf.Sin(t*Mathf.PI*6)*.002f;targetAlpha=Mathf.SmoothStep(0,1,(t-.25f)/.55f);break;
                case RitualPovPhase.Choice:
                case RitualPovPhase.UnfamiliarBack:pose=TargetPose();targetAlpha=1;break;
                case RitualPovPhase.Reacting:pose=TargetPose();targetAlpha=1;pose.y+=Mathf.Sin(ritualElapsed/.4f*Mathf.PI)*.002f;break;
                case RitualPovPhase.Reveal:pose=TargetPose();targetAlpha=1;pose.z+=Mathf.SmoothStep(0,.07f,ritualElapsed/.7f);break;
                case RitualPovPhase.Vanish:pose=TargetPose();pose.z+=.07f;targetAlpha=1-Mathf.Clamp01(ritualElapsed/.55f);break;
                case RitualPovPhase.Returning:
                    pose=PovLerp(TargetPose(),WallPose(ritualRound+1),ritualElapsed/.65f);targetAlpha=1-Mathf.Clamp01(ritualElapsed/.3f);break;
                case RitualPovPhase.Lights:
                    pose=PovLerp(TargetPose(),new Vector3(.5f,.5f,1),ritualElapsed/.65f);
                    flash=ritualElapsed<.14f?.55f:ritualElapsed>.32f&&ritualElapsed<.44f?.34f:0;break;
                case RitualPovPhase.Apparition:
                case RitualPovPhase.Escape:pose=new Vector3(.5f,.5f,1);break;
            }
            float x=Mathf.Clamp(50-pose.x*pose.z*100,100*(1-pose.z),0);
            float y=Mathf.Clamp(50-pose.y*pose.z*100,100*(1-pose.z),0);
            RitualPan=new Vector2(x,y);RitualZoom=pose.z;
            // These transforms affect only a UI Toolkit rectangle. No Camera or 3D transform is moved.
            ritualWorld.style.transformOrigin=new TransformOrigin(Length.Percent(0),Length.Percent(0),0);
            ritualWorld.style.translate=new Translate(Length.Percent(x),Length.Percent(y),0);
            ritualWorld.style.scale=new Scale(new Vector3(pose.z,pose.z,1));
            var targetArt=ritualRound==4&&((ritualPhase==RitualPovPhase.Reveal&&ritualElapsed>=.3f)||ritualPhase==RitualPovPhase.Vanish)?characterLibrary?.smilingGhost:RitualArtwork(ritualRound);
            if(targetArt!=null&&ritualTarget.style.backgroundImage.value.sprite!=targetArt)ritualTarget.style.backgroundImage=new StyleBackground(targetArt);
            float breath=Mathf.Sin(ritualMotionTime*1.8f),recoil=0,turnOffset=0;
            if(ritualPhase==RitualPovPhase.Reacting)recoil=Mathf.Sin(ritualElapsed/.4f*Mathf.PI)*-3;
            if(ritualPhase==RitualPovPhase.Reveal){
                // A quick two-pose 2D cut: never squash a face to imitate a 3D rotation.
                targetAlpha*=ritualElapsed<.2f?1:ritualElapsed<.3f?1-(ritualElapsed-.2f)/.1f:Mathf.Clamp01((ritualElapsed-.3f)/.1f);
                turnOffset=Mathf.Sin(Mathf.Clamp01(ritualElapsed/.45f)*Mathf.PI)*4;
            }
            ritualTarget.style.transformOrigin=new TransformOrigin(Length.Percent(50),Length.Percent(45),0);
            ritualTarget.style.translate=new Translate(turnOffset,breath*.65f+recoil,0);
            ritualTarget.style.scale=new Scale(new Vector3(1+breath*.002f,1+breath*.003f,1));
            ritualTarget.style.opacity=targetAlpha;ritualFlash.style.opacity=flash;
            ritualFriends.style.display=ritualPhase==RitualPovPhase.Lights?DisplayStyle.Flex:DisplayStyle.None;
            bool choice=ritualPhase==RitualPovPhase.Choice&&ritualWaitCooldown<=0;
            ritualTapButton.SetEnabled(choice);ritualWaitButton.SetEnabled(choice);
            string status=ritualPhase==RitualPovPhase.Waiting?"Tiếng bước chân phía sau lưng.":
                ritualPhase==RitualPovPhase.Touched?"Một cái vỗ nhẹ lên vai. Đến lượt Nam.":
                ritualPhase==RitualPovPhase.Walking?"Nam rời góc phòng, lần về phía trước.":
                ritualPhase==RitualPovPhase.Choice?(ritualWaitCooldown>0?"Nam đứng yên, lắng nghe. Vẫn có thể chọn lại.":ritualRound==4?"Góc này đáng lẽ phải trống...":"Trước mặt là một bờ vai."):
                ritualPhase==RitualPovPhase.UnfamiliarBack?"Một tấm lưng xa lạ.":
                ritualPhase==RitualPovPhase.Reacting?"Bờ vai khẽ động.":
                ritualPhase==RitualPovPhase.Reveal?(ritualDeclined?"Bóng người chậm rãi quay lại...":"Vai lạnh ngắt..."):
                ritualPhase==RitualPovPhase.Vanish?"Bóng người tan biến.":
                ritualPhase==RitualPovPhase.Returning?"Người vừa được vỗ vai tiếp tục lượt kế tiếp.":
                ritualPhase==RitualPovPhase.Lights?"Bốn người. Vẫn chỉ có bốn người...":
                ritualPhase==RitualPovPhase.Apparition?"Có ai ngoài cửa.":"Phải rời khỏi đây.";
            if(ritualStatus.text!=status)ritualStatus.text=status;
        }
    }
}
