using System.Collections.Generic;
using LastDawn.Animation;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace LastDawn.EditorTools.Art
{
    /// <summary>
    /// Crea los Animator Controllers con los estados, parámetros y transiciones de Personajes_Animaciones.md
    /// (§4.1–4.3, §5.1 y §7). Los clips se crean vacíos con los nombres de archivo del documento (§9) y se
    /// rellenan con <see cref="SpriteSheetTools"/> cuando existan los sprites definitivos. Si un clip ya existe,
    /// no se sobrescribe.
    /// </summary>
    public static class AnimatorBuilder
    {
        public const string CharactersRoot = "Assets/Art/Characters";
        public const string EnemiesRoot = "Assets/Art/Enemies";

        public static string ControllerPath(string folder, string name) => $"{folder}/{name}.controller";

        [MenuItem("Last Dawn/Arte/Crear Animator Controllers")]
        public static string BuildAll()
        {
            BuildPlayer("Alex", true);
            BuildPlayer("Eva", false);
            BuildEnemy("MutatedRat", "rat", "Run");
            BuildEnemy("GiantCockroach", "roach", "Walk");
            AssetDatabase.SaveAssets();
            return "Animator Controllers creados";
        }

        static AnimationClip Clip(string folder, string fileName, bool loop)
        {
            ProjectSetup.EnsureFolder(folder);
            var path = $"{folder}/{fileName}.anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip != null) return clip;
            clip = new AnimationClip { name = fileName, frameRate = 12f };
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        static AnimatorController NewController(string path)
        {
            AssetDatabase.DeleteAsset(path);
            var c = AnimatorController.CreateAnimatorControllerAtPath(path);
            c.AddParameter(AnimParams.Speed, AnimatorControllerParameterType.Float);
            c.AddParameter(AnimParams.Attack, AnimatorControllerParameterType.Trigger);
            c.AddParameter(AnimParams.Hurt, AnimatorControllerParameterType.Trigger);
            c.AddParameter(AnimParams.Dead, AnimatorControllerParameterType.Bool);
            return c;
        }

        static AnimatorStateTransition To(AnimatorState from, AnimatorState to, bool exitTime = false, float duration = 0f)
        {
            var t = from.AddTransition(to);
            t.hasExitTime = exitTime;
            t.exitTime = exitTime ? 1f : 0f;
            t.duration = duration;
            t.hasFixedDuration = true;
            return t;
        }

        static void When(AnimatorStateTransition t, AnimatorConditionMode mode, float threshold, string param) =>
            t.AddCondition(mode, threshold, param);

        static void BuildPlayer(string name, bool isAlex)
        {
            var folder = $"{CharactersRoot}/{name}";
            var anims = $"{folder}/Animations";
            var p = name.ToLowerInvariant();
            var c = NewController(ControllerPath(folder, name));
            c.AddParameter(AnimParams.VerticalSpeed, AnimatorControllerParameterType.Float);
            c.AddParameter(AnimParams.Grounded, AnimatorControllerParameterType.Bool);
            c.AddParameter(AnimParams.IsRunning, AnimatorControllerParameterType.Bool);
            c.AddParameter(AnimParams.Interacting, AnimatorControllerParameterType.Bool);
            c.AddParameter(AnimParams.Crouched, AnimatorControllerParameterType.Bool);
            var sm = c.layers[0].stateMachine;

            AnimatorState S(string state, string file, bool loop, Vector2 pos)
            {
                var s = sm.AddState(state, pos);
                s.motion = Clip(anims, file, loop);
                return s;
            }

            var idle = S("Idle", p + "_idle", true, new Vector2(300, 0));
            var walk = S("Walk", p + "_walk", true, new Vector2(550, 0));
            var run = S("Run", p + "_run", true, new Vector2(800, 0));
            var jump = S("Jump", p + "_jump", false, new Vector2(550, 150));
            var fall = S("Fall", p + "_fall", true, new Vector2(800, 150));
            var land = S("Land", p + "_land", false, new Vector2(300, 150));
            var damage = S("TakeDamage", p + "_damage", false, new Vector2(50, 300));
            var death = S("Death", p + "_death", false, new Vector2(50, 400));
            var iStart = S("Interact_Start", p + "_interact_start", false, new Vector2(300, -150));
            var iLoop = S("Interact_Loop", p + "_interact_loop", true, new Vector2(550, -150));
            var iEnd = S("Interact_End", p + "_interact_end", false, new Vector2(800, -150));
            var crouch = S("Crouch", p + "_crouch", true, new Vector2(50, 0));
            var crouchStart = S("Crouch_Start", p + "_crouch_start", false, new Vector2(50, -150));
            var crouchEnd = S("Crouch_End", p + "_crouch_end", false, new Vector2(-200, 0));
            sm.defaultState = idle;

            // Agacharse (añadido por decisión del usuario, nov. 2026): bajar, bucle agachado y levantarse,
            // como la interacción. Si se suelta a medio bajar, vuelve directamente a Idle.
            foreach (var g in new[] { idle, walk, run })
                When(To(g, crouchStart, false, 0.05f), AnimatorConditionMode.If, 0, AnimParams.Crouched);
            To(crouchStart, crouch, true);
            When(To(crouchStart, idle, false, 0.05f), AnimatorConditionMode.IfNot, 0, AnimParams.Crouched);
            When(To(crouch, crouchEnd), AnimatorConditionMode.IfNot, 0, AnimParams.Crouched);
            When(To(crouchEnd, crouchStart), AnimatorConditionMode.If, 0, AnimParams.Crouched);
            To(crouchEnd, idle, true);

            // §5.1 Transiciones de movimiento.
            When(To(idle, walk, false, 0.05f), AnimatorConditionMode.Greater, 0.1f, AnimParams.Speed);
            When(To(walk, idle, false, 0.05f), AnimatorConditionMode.Less, 0.1f, AnimParams.Speed);
            When(To(walk, run, false, 0.08f), AnimatorConditionMode.If, 0, AnimParams.IsRunning);
            When(To(run, walk, false, 0.08f), AnimatorConditionMode.IfNot, 0, AnimParams.IsRunning);
            foreach (var g in new[] { idle, walk, run })
            {
                var tj = To(g, jump);
                When(tj, AnimatorConditionMode.IfNot, 0, AnimParams.Grounded);
                When(tj, AnimatorConditionMode.Greater, 0.1f, AnimParams.VerticalSpeed);
                var tf = To(g, fall, false, 0.05f);
                When(tf, AnimatorConditionMode.IfNot, 0, AnimParams.Grounded);
                When(tf, AnimatorConditionMode.Less, -0.5f, AnimParams.VerticalSpeed);
            }
            When(To(jump, fall, false, 0.05f), AnimatorConditionMode.Less, 0f, AnimParams.VerticalSpeed);
            When(To(jump, land), AnimatorConditionMode.If, 0, AnimParams.Grounded);
            When(To(fall, land), AnimatorConditionMode.If, 0, AnimParams.Grounded);
            To(land, idle, true, 0.05f);

            // Interacción mantenida: inicio, bucle y salida al soltar.
            When(To(idle, iStart), AnimatorConditionMode.If, 0, AnimParams.Interacting);
            When(To(walk, iStart), AnimatorConditionMode.If, 0, AnimParams.Interacting);
            To(iStart, iLoop, true);
            When(To(iLoop, iEnd), AnimatorConditionMode.IfNot, 0, AnimParams.Interacting);
            When(To(iStart, iEnd), AnimatorConditionMode.IfNot, 0, AnimParams.Interacting);
            To(iEnd, idle, true);

            // Combate.
            if (isAlex)
            {
                // §4.2: apuntar/disparar/recuperar sin detener el movimiento.
                var shoot = S("ShootPistol", "alex_shoot_pistol", false, new Vector2(300, 300));
                var shootWalk = S("ShootWalk", "alex_shoot_walk", false, new Vector2(550, 300));
                var shootRun = S("ShootRun", "alex_shoot_run", false, new Vector2(800, 300));
                var shootJump = S("ShootJump", "alex_shoot_jump", false, new Vector2(1050, 150));
                var recovery = S("ShootRecovery", "alex_shoot_recovery", false, new Vector2(300, 450));
                Clip(anims, "alex_aim_pistol", false); // parte de la secuencia; disponible para el arte
                When(To(idle, shoot), AnimatorConditionMode.If, 0, AnimParams.Attack);
                When(To(walk, shootWalk), AnimatorConditionMode.If, 0, AnimParams.Attack);
                When(To(run, shootRun), AnimatorConditionMode.If, 0, AnimParams.Attack);
                When(To(jump, shootJump), AnimatorConditionMode.If, 0, AnimParams.Attack);
                When(To(fall, shootJump), AnimatorConditionMode.If, 0, AnimParams.Attack);
                var shootCrouch = S("ShootCrouch", "alex_shoot_crouch", false, new Vector2(50, 150));
                When(To(crouch, shootCrouch), AnimatorConditionMode.If, 0, AnimParams.Attack);
                When(To(crouchStart, shootCrouch), AnimatorConditionMode.If, 0, AnimParams.Attack);
                To(shootCrouch, crouch, true, 0.05f);
                To(shoot, recovery, true);
                To(recovery, idle, true, 0.05f);
                To(shootWalk, walk, true, 0.05f);
                To(shootRun, run, true, 0.05f);
                To(shootJump, fall, true, 0.05f);
            }
            else
            {
                // §4.3: solo tajo horizontal (suelo) y en el aire. Ascendente y fuerte: PENDIENTE.
                var slash = S("HorizontalSlash", "eva_horizontal_slash", false, new Vector2(300, 300));
                var air = S("AirSlash", "eva_air_slash", false, new Vector2(800, 300));
                var recovery = S("AttackRecovery", "eva_attack_recovery", false, new Vector2(300, 450));
                foreach (var g in new[] { idle, walk, run, crouch, crouchStart })
                {
                    var t = To(g, slash);
                    When(t, AnimatorConditionMode.If, 0, AnimParams.Attack);
                    When(t, AnimatorConditionMode.If, 0, AnimParams.Grounded);
                }
                foreach (var a in new[] { jump, fall })
                    When(To(a, air), AnimatorConditionMode.If, 0, AnimParams.Attack);
                To(slash, recovery, true);
                To(recovery, idle, true, 0.05f);
                To(air, fall, true, 0.05f);
            }

            // Daño y muerte desde cualquier estado compatible.
            var hurt = sm.AddAnyStateTransition(damage);
            hurt.AddCondition(AnimatorConditionMode.If, 0, AnimParams.Hurt);
            hurt.AddCondition(AnimatorConditionMode.IfNot, 0, AnimParams.Dead);
            hurt.canTransitionToSelf = false;
            hurt.duration = 0f;
            To(damage, idle, true, 0.05f);
            var die = sm.AddAnyStateTransition(death);
            die.AddCondition(AnimatorConditionMode.If, 0, AnimParams.Dead);
            die.canTransitionToSelf = false;
            die.duration = 0f;
            EditorUtility.SetDirty(c);
        }

        static void BuildEnemy(string folderName, string prefix, string moveState)
        {
            var folder = $"{EnemiesRoot}/{folderName}";
            var anims = $"{folder}/Animations";
            var c = NewController(ControllerPath(folder, folderName));
            var sm = c.layers[0].stateMachine;
            AnimatorState S(string state, string file, bool loop, Vector2 pos)
            {
                var s = sm.AddState(state, pos);
                s.motion = Clip(anims, file, loop);
                return s;
            }
            var idle = S("Idle", prefix + "_idle", true, new Vector2(300, 0));
            var move = S(moveState, prefix + "_" + moveState.ToLowerInvariant(), true, new Vector2(550, 0));
            var attack = S("Attack", prefix + "_attack", false, new Vector2(550, 150));
            var damage = S("TakeDamage", prefix + "_damage", false, new Vector2(300, 300));
            var death = S("Death", prefix + "_death", false, new Vector2(300, 400));
            sm.defaultState = idle;
            When(To(idle, move, false, 0.05f), AnimatorConditionMode.Greater, 0.1f, AnimParams.Speed);
            When(To(move, idle, false, 0.05f), AnimatorConditionMode.Less, 0.1f, AnimParams.Speed);
            When(To(idle, attack), AnimatorConditionMode.If, 0, AnimParams.Attack);
            When(To(move, attack), AnimatorConditionMode.If, 0, AnimParams.Attack);
            To(attack, idle, true, 0.05f);
            var hurt = sm.AddAnyStateTransition(damage);
            hurt.AddCondition(AnimatorConditionMode.If, 0, AnimParams.Hurt);
            hurt.AddCondition(AnimatorConditionMode.IfNot, 0, AnimParams.Dead);
            hurt.canTransitionToSelf = false;
            To(damage, idle, true, 0.05f);
            var die = sm.AddAnyStateTransition(death);
            die.AddCondition(AnimatorConditionMode.If, 0, AnimParams.Dead);
            die.canTransitionToSelf = false;
            EditorUtility.SetDirty(c);
        }

        public static IEnumerable<string> StateNames(AnimatorController c)
        {
            foreach (var s in c.layers[0].stateMachine.states) yield return s.state.name;
        }
    }
}
