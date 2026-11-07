using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.InputSystem;

namespace LastDawn.Tests.EditMode
{
    /// <summary>Esquema de teclas acordado (noviembre de 2026).</summary>
    public class ControlsTests
    {
        static string[] Paths(string map, string action) =>
            AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Input/LastDawnControls.inputactions")
                .FindActionMap(map, true).FindAction(action, true).bindings
                .Where(b => !b.isComposite).Select(b => b.path).ToArray();

        [TestCase("Alex", "Jump", "<Keyboard>/space")]
        [TestCase("Alex", "Attack", "<Keyboard>/f")]
        [TestCase("Alex", "Interact", "<Keyboard>/e")]
        [TestCase("Alex", "Crouch", "<Keyboard>/s")]
        [TestCase("Eva", "Jump", "<Keyboard>/enter")]
        [TestCase("Eva", "Attack", "<Keyboard>/l")]
        [TestCase("Eva", "Interact", "<Keyboard>/rightShift")]
        [TestCase("Eva", "Crouch", "<Keyboard>/downArrow")]
        [TestCase("Global", "Pause", "<Keyboard>/escape")]
        public void Binding(string map, string action, string path) => Assert.Contains(path, Paths(map, action));

        [Test]
        public void Movement_AlexAD_EvaArrows()
        {
            CollectionAssert.IsSupersetOf(Paths("Alex", "Move"), new[] { "<Keyboard>/a", "<Keyboard>/d" });
            CollectionAssert.IsSupersetOf(Paths("Eva", "Move"), new[] { "<Keyboard>/leftArrow", "<Keyboard>/rightArrow" });
        }

        [Test]
        public void NoKeyIsSharedBetweenAlexAndEva()
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Input/LastDawnControls.inputactions");
            var alex = asset.FindActionMap("Alex").bindings.Where(b => !b.isComposite).Select(b => b.path);
            var eva = asset.FindActionMap("Eva").bindings.Where(b => !b.isComposite).Select(b => b.path);
            CollectionAssert.IsEmpty(alex.Intersect(eva));
        }
    }
}
