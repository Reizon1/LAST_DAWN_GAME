using System.Linq;
using LastDawn.Animation;
using UnityEditor;
using UnityEditor.Animations;

namespace LastDawn.EditorTools.Art
{
    public static class CombatAnimatorPolish
    {
        [MenuItem("Last Dawn/Arte/Corregir combate e interacción")]
        public static void Apply()
        {
            Patch("Alex", true);
            Patch("Eva", false);
            AssetDatabase.SaveAssets();
        }

        public static void Patch(string name, bool alex)
        {
            var path = $"Assets/Art/Characters/{name}/{name}.controller";
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (controller == null) return;
            var states = controller.layers[0].stateMachine.states.ToDictionary(item => item.state.name, item => item.state);
            var interaction = new[] { "Interact_Start", "Interact_Loop", "Interact_End" };
            foreach (var source in interaction)
            {
                if (alex)
                {
                    Add(states, source, "ShootJump", (AnimParams.Attack, AnimatorConditionMode.If),
                        (AnimParams.Grounded, AnimatorConditionMode.IfNot));
                    Add(states, source, "ShootCrouch", (AnimParams.Attack, AnimatorConditionMode.If),
                        (AnimParams.Grounded, AnimatorConditionMode.If), (AnimParams.Crouched, AnimatorConditionMode.If));
                    Add(states, source, "ShootPistol", (AnimParams.Attack, AnimatorConditionMode.If),
                        (AnimParams.Grounded, AnimatorConditionMode.If), (AnimParams.Crouched, AnimatorConditionMode.IfNot));
                }
                else
                {
                    Add(states, source, "AirSlash", (AnimParams.Attack, AnimatorConditionMode.If),
                        (AnimParams.Grounded, AnimatorConditionMode.IfNot));
                    Add(states, source, "HorizontalSlash", (AnimParams.Attack, AnimatorConditionMode.If),
                        (AnimParams.Grounded, AnimatorConditionMode.If));
                }
            }

            if (alex)
            {
                Add(states, "ShootCrouch", "AimHold", (AnimParams.Crouched, AnimatorConditionMode.IfNot),
                    (AnimParams.Grounded, AnimatorConditionMode.If), (AnimParams.Aiming, AnimatorConditionMode.If));
                Add(states, "ShootJump", "AimHold", (AnimParams.Grounded, AnimatorConditionMode.If),
                    (AnimParams.Aiming, AnimatorConditionMode.If));
            }
            EditorUtility.SetDirty(controller);
        }

        static void Add(System.Collections.Generic.IDictionary<string, AnimatorState> states, string from,
            string to, params (string parameter, AnimatorConditionMode mode)[] conditions)
        {
            if (!states.TryGetValue(from, out var source) || !states.TryGetValue(to, out var target)) return;
            if (source.transitions.Any(transition => transition.destinationState == target &&
                transition.conditions.Length == conditions.Length && conditions.All(condition =>
                    transition.conditions.Any(existing => existing.parameter == condition.parameter &&
                        existing.mode == condition.mode)))) return;
            var result = source.AddTransition(target);
            result.hasExitTime = false;
            result.duration = 0f;
            result.hasFixedDuration = true;
            result.interruptionSource = TransitionInterruptionSource.SourceThenDestination;
            foreach (var condition in conditions) result.AddCondition(condition.mode, 0f, condition.parameter);
        }
    }
}
