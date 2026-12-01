using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using NUnit.Framework;
using Spread.Application;
using Spread.Domain;

namespace Spread.Tests
{
    public class SpreadSessionTests
    {
        private const float Frame = 1f / 60f;

        private class FakeOutput : ISpreadOutput
        {
            public readonly List<ShotData> Shots = new List<ShotData>();
            public IReadOnlyList<ShotData> Cloud;
            public SpreadState State;

            public void ShotFired(ShotData shot) => Shots.Add(shot);
            public void CloudFired(IReadOnlyList<ShotData> shots) => Cloud = shots;
            public void Cleared() { }
            public void Show(SpreadState state) => State = state;
        }

        private FakeOutput _output;
        private SpreadSession _session;

        [SetUp]
        public void SetUp()
        {
            _output = new FakeOutput();
            _session = new SpreadSession(new SpreadSettings(), _output);
        }

        private void Run(float seconds, bool trigger, bool moving = false)
        {
            int frames = (int)Math.Round(seconds / Frame);
            for (int i = 0; i < frames; i++) _session.Advance(Frame, trigger, moving);
        }

        private Vector3[] Directions() => _output.Shots.Select(s => s.Direction).ToArray();

        private static float DegreesBetween(Vector3 a, Vector3 b)
        {
            // The cross product stays precise with tiny angles.
            double angle = Math.Atan2(Vector3.Cross(a, b).Length(), Vector3.Dot(a, b));
            return (float)(angle * 180.0 / Math.PI);
        }

        [Test]
        public void FirstShotGoesExactlyToTheCenter()
        {
            Run(Frame, true);
            Assert.AreEqual(Vector3.UnitZ, _output.Shots[0].Direction);
        }

        [Test]
        public void SixShotsPerSecond()
        {
            Run(2f, true);
            Assert.AreEqual(12, _output.Shots.Count);
        }

        [Test]
        public void ConeGrowsUpToTheMaximum()
        {
            Run(3f, true);
            Assert.AreEqual(0f, _output.Shots[0].ConeDegrees);
            Assert.AreEqual(0.6f, _output.Shots[1].ConeDegrees, 0.001f);
            Assert.AreEqual(1.2f, _output.Shots[2].ConeDegrees, 0.001f);
            Assert.AreEqual(4f, _output.Shots.Last().ConeDegrees, 0.001f);
        }

        [Test]
        public void RestingRecoversTheExactShot()
        {
            Run(1f, true);
            Run(0.1f, false);
            Assert.IsFalse(_output.State.NextShotExact);

            Run(1f, false);
            Assert.IsTrue(_output.State.NextShotExact);
        }

        [Test]
        public void RecoveryGoesFromZeroToOne()
        {
            Run(Frame, true);
            float last = _output.State.Recovery;
            Assert.Less(last, 0.1f);

            for (int i = 0; i < 60; i++)
            {
                Run(Frame, false);
                Assert.GreaterOrEqual(_output.State.Recovery, last);
                last = _output.State.Recovery;
            }

            Assert.AreEqual(1f, last);
        }

        [Test]
        public void MovingOpensTheCone()
        {
            Run(Frame, false, true);
            Assert.AreEqual(1.5f, _output.State.ConeDegrees, 0.001f);
            Assert.IsFalse(_output.State.NextShotExact);
        }

        [Test]
        public void EveryBulletStaysInsideItsCone()
        {
            _session.SetMode(FireMode.BloomAndRecoil);
            Run(10f, true);
            _session.FireCloud();
            foreach (ShotData shot in _output.Shots.Concat(_output.Cloud))
                Assert.LessOrEqual(DegreesBetween(shot.Direction, shot.AimDirection), shot.ConeDegrees + 0.01f);
        }

        [Test]
        public void CloudSpreadsEvenlyOverTheCircle()
        {
            _session.FireCloud();
            Assert.AreEqual(500, _output.Cloud.Count);

            // Half the radius holds a quarter of the area: about 125 of 500.
            int inner = _output.Cloud.Count(s => DegreesBetween(s.Direction, Vector3.UnitZ) < 2f);
            Assert.That(inner, Is.InRange(95, 155));
        }

        [Test]
        public void SameSeedSameBullets()
        {
            _session.StartBurst();
            Run(3f, false);
            Vector3[] first = Directions();

            _output.Shots.Clear();
            _session.Clear();
            _session.StartBurst();
            Run(3f, false);

            Assert.AreEqual(10, first.Length);
            CollectionAssert.AreEqual(first, Directions());
        }

        [Test]
        public void NoSpreadAlwaysHitsTheSamePoint()
        {
            _session.SetMode(FireMode.NoSpread);
            Run(2f, true);
            Assert.IsTrue(_output.Shots.All(s => s.Direction == Vector3.UnitZ));
        }

        [Test]
        public void RecoilFollowsTheSamePattern()
        {
            _session.SetMode(FireMode.Recoil);
            Run(1f, true);
            Vector3[] first = Directions();

            // No luck: the bullet goes where the crosshair is, and it climbs.
            Assert.IsTrue(_output.Shots.All(s => s.Direction == s.AimDirection));
            for (int i = 1; i < first.Length; i++) Assert.Greater(first[i].Y, first[i - 1].Y);
            Assert.Greater(first.Last().X, 0f);

            Run(2f, false);
            Assert.AreEqual(Vector2.Zero, _output.State.AimOffset);

            _output.Shots.Clear();
            Run(1f, true);
            CollectionAssert.AreEqual(first, Directions());
        }

        [Test]
        public void BloomPerShotCanBeChanged()
        {
            _session.ChangeBloomPerShot(-10f);
            Run(1f, true);
            Assert.IsTrue(_output.Shots.All(s => s.ConeDegrees == 0f));
        }
    }
}
