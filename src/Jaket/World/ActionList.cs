namespace Jaket.World;

using Logic;
using UnityEngine;
using UnityEngine.UI;

using Jaket.Assets;
using Jaket.Content;
using Jaket.Net;
using Jaket.UI.Fragments;
using Jaket.UI.Lib;

/// <summary> List of all interactions with the world. Will replenish over time. </summary>
public static class ActionList
{
    /// <summary> All actions, including vanilla and custom ones. </summary>
    private static Action[] all;
    /// <summary> Identifiers of last vanilla and custom actions. </summary>
    private static int vanilla, custom;
    /// <summary> Whether all of the vanilla actions are loaded. </summary>
    private static bool locked;

    /// <summary> Adds the given action to the global list, taking vanilla and custom identifiers into account. </summary>
    public static void Add(Action action)
    {
        all ??= new Action[byte.MaxValue + 1];
        int i = locked ? vanilla + custom++ : vanilla++;

        if (i < all.Length)
            (all[i] = action).Identifier = i;
        else
            Log.Error($"[WRLD] Out of identifiers for actions");
    }

    /// <summary> Iterates each action in the global list that is suitable for the current scene and predicate. </summary>
    public static void Each(Pred<Action> pred, Cons<Action> cons)
    {
        for (int i = 0; i < vanilla + custom; i++) if (all[i].Valid && pred(all[i])) cons(all[i]);
    }

    /// <summary> Returns a dynamic action with the given identifier. </summary>
    public static Action At(int id) => all[id].Valid && all[id].Dynamic ? all[id] : null;

    /// <summary> Adds vanilla actions to the global list, and locks their index to prevent custom ones from interfering. </summary>
    public static void Load()
    {
        string l; // decreases the size of further lines

        #region 0-1
        l = "Level 0-1";

        ActionType.Fact(l, "3 - Gun Room/TitleActivator@10", true, o =>
        {
            var prev = o.events.toDisActivateObjects;
            var next = o.events.toDisActivateObjects = [ prev.Find(o => o.name == "Spot Light") ];

            o.events.onActivate.AddListener(() =>
            {
                var blck = prev.Find(o => o.name == "Blockers");

                blck.DefChild(0).GetComponentsInChildren<Renderer>().Each(Dest);
                blck.DefChild(1).Disable();
                blck.DefChild(2).Disable();
            });
            o.events.toActivateObjects.Each(o => o.name == "Cube", o => o.GetComponents<Collider>().Each(Dest));
        });

        ActionType.Fact(l, "AltStartFiller/AltStart@00", true, o =>
        {
            var prev = o.events.toDisActivateObjects;
            var next = o.events.toDisActivateObjects = [ prev[0], prev[^1] ];

            o.events.onActivate.AddListener(() =>
            {
                prev[4].GetComponentsInChildren<Renderer>().Each(Dest);
                prev[5].Disable();
                prev[8].Disable();
            });
        });

        ActionType.Act(l, "13 Content/Trigger@00"); // boss

        #endregion
        #region 0-2
        l = "Level 0-2";

        ActionType.Dest(l, "3 Nonstuff/Swordsmachine Trigger@09");
        ActionType.Dest(l, "3B Enemies/Activator@00");
        ActionType.Dest(l, "4 - Swordsmachine Hallway/Invisible Wall@31");

        ActionType.Fact(l, "Enemies/Wave 2 Trigger@02", false, Dest);
        ActionType.Find(l, "Door (Large) With Controllers (3)/Door (Large)@00", t => t.Get<Door>(d => d.Lock()));
        ActionType.Dest(l, "7 Nonstuff/Invisible Wall@11");
        ActionType.Act(l, "7 Contents/PlayerDoorUnlocker@10");

        ActionType.Dest(l, "5B Nonstuff/Altar@15"); // duplicate
        ActionType.Fact(l, "8 Contents/Trigger@00", false, Dest);
        ActionType.Act(l, "10B Contents/Trigger@00"); // boss

        ActionType.Find(l, "7B - Bonus Platforming/Cube (48)@24", t => t.localPosition += Vector3.right * 6f);
        ActionType.Find(l, "7B - Bonus Platforming/Grinders@03", t => t.localPosition += Vector3.right * .2f);

        #endregion
        #region 0-3
        l = "Level 0-3";

        ActionType.Scr(l, "1 Content/Trigger@02");
        ActionType.Scr(l, "10 Contents/Trigger@03");

        ActionType.Dest(l, "Boss Arena Contents/NeoBreakable@03");
        ActionType.Act(l, "Boss Arena Contents/Cube (1)@01"); // boss

        #endregion
        #region 0-4
        l = "Level 0-4";

        static void Chamber(Transform t, int i)
        {
            t.name = $"CoolingChamber ({i})";
            t.GetComponentsInChildren<ObjectActivator>(true).Each
            (
                o => o.delay == 2.5f,
                o => o.events.onActivate.AddListener(() => Events.Post(() =>
                {
                    World.Reset(o.Path);
                    t.GetComponentInChildren<ItemTrigger>().requests = 0;
                }))
            );
        }

        ActionType.Find(l, "3 Nonstuff/CoolingChamber@03", t => Chamber(t, 0));
        ActionType.Find(l, "3 Nonstuff/CoolingChamber (1)@04", t => Chamber(t, 1));
        ActionType.Find(l, "6 Nonstuff/CoolingChamber@17", t => Chamber(t, 2));

        ActionType.Act(l, "CoolingChamber (0)/Sequence@05");
        ActionType.Act(l, "CoolingChamber (1)/Sequence@05");
        ActionType.Act(l, "CoolingChamber (2)/Sequence@05");

        ActionType.Act(l, "Enemies/Wave 1 Trigger@00");

        #endregion
        #region 0-5
        l = "Level 0-5";

        ActionType.Fact(l, "4 Contents/Cube@00", true, o => o.events.toDisActivateObjects[0] = null); // unloader
        ActionType.Find(l, "4 Contents/Enemies@02", t => t.Get<ActivateNextWaveHP>(o =>
        {
            if (LobbyController.IsOwner)
                o.health = 75f;
            else
                Dest(o);
        }));

        ActionType.Act(l, "4 Contents/Cube@00"); // boss
        ActionType.Act(l, "Hellgate/DelayedDoorActivation@03");
        ActionType.Turn(l, "/5 - Final Hallway@00");

        #endregion
        #region 0-S
        l = "Level 0-S";

        ActionType.Run(l, () => nm.modNoJump = true);

        #endregion
        #region 1-1
        l = "Level 1-1";

        ActionType.Dest(l, "3 - Skull Field/Altar@10"); // duplicate
        ActionType.Dest(l, "4 - Altar Field/Altar@07"); // duplicate
        ActionType.Dest(l, "11 Nonstuff/Altar@01"); // duplicate

        #endregion
        #region 1-2
        l = "Level 1-2";

        ActionType.Dest(l, "1 Nonstuff/Altar@02"); // duplicate
        ActionType.Dest(l, "1 Nonstuff/Altar (1)@04"); // duplicate
        ActionType.Dest(l, "3 Nonstuff/Altar@08"); // duplicate

        ActionType.Act(l, "4-2 Connector/BurningActivator@09", _ =>
        {
            if (Teleporter.Inside(-40f, -16f, 300f, 40f, 32f, 380f)) Teleporter.Flash();

            GameAssets.Prefab("p/Breaks/BreakParticleBig.prefab", p => Inst(p, new(-20f, 24f, 400f), null));
        });

        ActionType.Act(l, "Tesla Coils/Activated@02");
        ActionType.Act(l, "7 Stuff/Cube@01");
        ActionType.Act(l, "Enemies/Cube@00");
        ActionType.Act(l, "CV11 Stuff/Cube@05");
        ActionType.Act(l, "CV11 Stuff/Cube (1)@03");
        ActionType.Act(l, "CV11 Stuff/Cube (2)@06");

        #endregion
        #region 1-3
        l = "Level 1-3";

        ActionType.Act(l, "Wave 3/Trigger@00");
        ActionType.Act(l, "Enemies/Trigger C@08");

        ActionType.Find(l, "/LargeDoorSmaller@00", t => t.Get<Door>(d => d.Lock()));
        ActionType.Find(l, "S Stuff/Enemies@00", t => t.Get<ActivateNextWave>(a => a.toActivate =
        [
            Create("Open", a.transform).Add<ObjectActivator>(o =>
            {
                o.events = new() { onActivate = new() };
                o.events.onActivate.AddListener(() => ObjFind("LargeDoorSmaller").Get<Door>(d => { d.Unlock(); d.Open(); }));
            }
            ).Disable().Get<Transform>(t => t.SetAsFirstSibling()).gameObject
        ]));
        ActionType.Act(l, "Enemies/Open@00");

        ActionType.Find(l, "Enemy/Mass@01", t => t.Get<EventOnDestroy>(Dest));

        #endregion
        #region 1-4
        l = "Level 1-4";

        ActionType.Dest(l, "3C Nonstuff/Altar 1@03"); // duplicate
        ActionType.Dest(l, "3C Nonstuff/Altar 2@04"); // duplicate
        ActionType.Dest(l, "3C Nonstuff/Altar 3@05"); // duplicate

        ActionType.Find(l, "/3DLS - Revolver Altar@00", t => t.Add<Entity.Identifier>(i => Checkpoints.Mark(i.gameObject)));
        ActionType.Dest(l, "V2 Event/Trigger@02");
        ActionType.Find(l, "/Checkpoint (1)@00", t => t.localPosition += Vector3.forward * .5f);

        ActionType.Act(l, "Door/Cube@00", t => // boss
        {
            if (!Teleporter.Inside(-35f, -18f, 577f, 35f, 22f, 647f)) Teleporter.Tp(new(0f, -19f, 578f));

            t.Get<DoorController>(d => d.dc.Close());
        });

        #endregion
        #region 1-S
        l = "Level 1-S";

        #endregion
        #region 2-1
        l = "Level 2-1";

        #endregion
        #region 2-2
        l = "Level 2-2";

        #endregion
        #region 2-3
        l = "Level 2-3";

        #endregion
        #region 2-4
        l = "Level 2-4";

        #endregion
        #region 2-S
        l = "Level 2-S";

        #endregion
        #region 3-1
        l = "Level 3-1";

        #endregion
        #region 3-2
        l = "Level 3-2";

        #endregion
        #region 4-1
        l = "Level 4-1";

        ActionType.Turn(l, "GreedTorch (2)/Flammable"); // for some reason you cannot set it on fire in vanilla game

        #endregion
        #region 4-2
        l = "Level 4-2";

        #endregion
        #region 4-3
        l = "Level 4-3";

        ActionType.Torches(l, new(0f, -10f, 310f));

        #endregion
        #region 4-4
        l = "Level 4-4";

        #endregion
        #region 4-S
        l = "Level 4-S";

        #endregion
        #region 5-1
        l = "Level 5-1";

        #endregion
        #region 5-2
        l = "Level 5-2";

        #endregion
        #region 5-3
        l = "Level 5-3";

        #endregion
        #region 5-4
        l = "Level 5-4";

        #endregion
        #region 5-S
        l = "Level 5-S";

        #endregion
        #region 6-1
        l = "Level 6-1";

        #endregion
        #region 6-2
        l = "Level 6-2";

        #endregion
        #region 7-1
        l = "Level 7-1";

        #endregion
        #region 7-2
        l = "Level 7-2";

        #endregion
        #region 7-3
        l = "Level 7-3";

        #endregion
        #region 7-4
        l = "Level 7-4";

        #endregion
        #region 7-S
        l = "Level 7-S";

        #endregion
        #region endless
        l = "Endless";

        #endregion
        #region museum
        l = "CreditsMuseum2";

        ActionType.Run(l, () => ResFind<MapIntSetter>().Each(Real, Dest));
        ActionType.Dest(l, "/__Gianni nightmare world");

        ActionType.Find(l, "Cube (6)/DevPlushie (Heckteck) (1)", t => t.name = "DevPlushie (Heckteck)");
        ActionType.Find(l, "Cube (4)/DevPlushie (1)", t => t.name = "DevPlushie (Lenval)");
        ActionType.Find(l, "Theater Plushies/DevPlushie (Vylet) Variant", t => t.name = "DevPlushie (Vylet)");
        ActionType.Find(l, "Theater Plushies/DevPlushie (Rhiannon) Variant", t => t.name = "DevPlushie (Rhiannon)");
        ActionType.Dest(l, "Dev_Space_ (11)/Cube (4)");
        ActionType.Dest(l, "Dev_Space_ (19)/Cube (4)");
        ActionType.Dest(l, "Dev_Space_ (20)/Cube (4)");

        #endregion
        #region all
        l = "All";

        ActionType.Window(l);
        ActionType.Statue(l);
        ActionType.Switch(l);
        ActionType.Flammable(l);
        ActionType.Arena(l);
        ActionType.Final(l);

        ActionType.Find(l, "PauseMenu/Restart Checkpoint", b =>
        {
            if (Gameflow.Mode.NoRestarts() || Spectator.Special)
            {
                b.GetComponentsInParent<PauseMenu>(true).Each(Dest);
                b.GetComponent<Button>().interactable = false;
            }
        });
        ActionType.Find(l, "PauseMenu/Restart Mission", b =>
        {
            if (Gameflow.Mode.NoRestarts() || Spectator.Special)
            {
                b.GetComponentsInParent<PauseMenu>(true).Each(Dest);
                b.GetComponent<Button>().interactable = LobbyController.IsOwner;
            }
        });
        // TODO merge these two and override the leave mission button
        // TODO maybe even replace those with harmony patches + call Movement.UpdateState

        #endregion
        #region beta
        l = "Main Menu";

        string info =
@"[31][b][red]!!! WARNING !!! WARNING !!! WARNING !!![][][]

This is a public [orange]beta test[] of Jaket. A lot of features are either still in development or subjects to change. Full release of the mod should be expected soon, but don't place your hops on it. It [orange]won't have Act I & II support[], for that you would need to wait a little bit more.
[12][i][gray]I know you've been waiting more than enough, but I can't work on the project all the time.[][][]
[12][i][gray]If you didn't know, I develop Jaket in solo.[][][]

In this beta only [orange]PRELUDE[]'s campaign is available. To start a match, open the lobby tab in a mission and press the [b]GAMEMODES[] button. You'll find the description of these gamemodes and their modifiers. More gamemodes will be released in the near future.
[12][i][gray]Yes, you can technically play fraud, but no - enemies won't sync.[][][]

I also wanted to say [red]thank YOU[] for your patience [red]:heart:[]
I know it's been two years since the last update, but I am, unfortunately, a human being too.


[31][b][red]!!! WARNING !!! WARNING !!! WARNING !!![][][]
[63][b][red]WARNING !!! WARNING[][][]
[31][b][red]!!! WARNING !!! WARNING !!! WARNING !!![][][]
[63][b][red]WARNING !!! WARNING[][][]
[31][b][red]!!! WARNING !!! WARNING !!! WARNING !!![][][]";

        ActionType.Find(l, "Main Menu (1)/V1", r => Tex.OnLoad(() =>
        {
            var root = Builder.Rect("Warning", r, new());

            Builder.Image(root, Tex.Back, Pal.semi);

            var text = Builder.Rect("Text", root, new(0f, 0f, -32f, -32f, Vector2.zero, Vector2.one));

            Builder.Text(text, info.ParseTags(), 24, Pal.white, TextAnchor.UpperLeft);
        }));

        // TODO remove later
        Each(a => a.Scene == "Main Menu", a => a.Perform(default));

        #endregion

        locked = true;

        Log.Info($"[WRLD] Loaded {vanilla} actions");
    }
}
