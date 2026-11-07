using System.IO;
using LastDawn.Core;
using NUnit.Framework;
using UnityEngine;

namespace LastDawn.Tests.EditMode
{
    public class SaveSystemTests
    {
        string _path;

        [SetUp]
        public void SetUp()
        {
            _path = Path.Combine(Path.GetTempPath(), "lastdawn_test_" + System.Guid.NewGuid().ToString("N") + ".json");
            SaveSystem.PathOverride = _path;
        }

        [TearDown]
        public void TearDown()
        {
            SaveSystem.PathOverride = null;
            if (File.Exists(_path)) File.Delete(_path);
        }

        [Test]
        public void NewGame_OnlyLevelOneUnlocked()
        {
            var data = SaveSystem.Load();
            Assert.IsTrue(data.IsUnlocked(1));
            Assert.IsFalse(data.IsUnlocked(2));
        }

        [Test]
        public void CompletingLevelOne_SavesJson_AndUnlocksLevelTwo()
        {
            SaveSystem.CompleteLevel(1);
            Assert.IsTrue(File.Exists(_path));
            var json = File.ReadAllText(_path);
            StringAssert.Contains("unlockedLevels", json);
            var loaded = SaveSystem.Load();
            Assert.IsTrue(loaded.IsCompleted(1));
            Assert.IsTrue(loaded.IsUnlocked(2));
        }

        [Test]
        public void CompletingTwice_DoesNotDuplicate()
        {
            SaveSystem.CompleteLevel(1);
            var data = SaveSystem.CompleteLevel(1);
            Assert.AreEqual(1, data.completedLevels.FindAll(l => l == 1).Count);
        }

        [Test]
        public void CorruptFile_FallsBackToNewSave()
        {
            File.WriteAllText(_path, "{ esto no es json");
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var data = SaveSystem.Load();
            Assert.IsTrue(data.IsUnlocked(1));
            Assert.IsFalse(data.IsUnlocked(2));
        }
    }
}
