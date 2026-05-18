using NUnit.Framework;
using System;
using System.IO;
using UnityEngine;

namespace Rounds2.Tests.EditMode
{
    public sealed class ArenaLayoutTests
    {
        [Test]
        public void Arena01UsesWiderHorizontalPlaySpace()
        {
            string scenePath = Path.Combine(Application.dataPath, "Scenes", "Arena01.unity");
            string scene = File.ReadAllText(scenePath);

            Assert.IsTrue(scene.Contains("m_LocalPosition: {x: -5.4, y: 0, z: 0}", StringComparison.Ordinal));
            Assert.IsTrue(scene.Contains("m_LocalPosition: {x: 5.4, y: 0, z: 0}", StringComparison.Ordinal));
            Assert.IsTrue(scene.Contains("m_LocalPosition: {x: -7.2, y: 0, z: 0}", StringComparison.Ordinal));
            Assert.IsTrue(scene.Contains("m_LocalPosition: {x: 7.2, y: 0, z: 0}", StringComparison.Ordinal));
            Assert.IsTrue(scene.Contains("m_LocalScale: {x: 14.7, y: 0.3, z: 1}", StringComparison.Ordinal));
            Assert.IsTrue(scene.Contains("orthographic size: 5.7", StringComparison.Ordinal));
        }

        [Test]
        public void ProjectSetupRegeneratesWiderArenaLayout()
        {
            string setupPath = Path.Combine(Application.dataPath, "Editor", "Rounds2ProjectSetup.cs");
            string setup = File.ReadAllText(setupPath);

            Assert.IsTrue(setup.Contains("CreateSpawnPoint(\"SpawnA\", new Vector3(-5.4f, 0f, 0f))", StringComparison.Ordinal));
            Assert.IsTrue(setup.Contains("CreateSpawnPoint(\"SpawnB\", new Vector3(5.4f, 0f, 0f))", StringComparison.Ordinal));
            Assert.IsTrue(setup.Contains("camera.orthographicSize = 5.7f", StringComparison.Ordinal));
            Assert.IsTrue(setup.Contains("CreateWall(\"LeftWall\", new Vector3(-7.2f, 0f, 0f), new Vector3(0.3f, 11.1f, 1f), wallSprite)", StringComparison.Ordinal));
            Assert.IsTrue(setup.Contains("CreateWall(\"RightWall\", new Vector3(7.2f, 0f, 0f), new Vector3(0.3f, 11.1f, 1f), wallSprite)", StringComparison.Ordinal));
        }
    }
}
