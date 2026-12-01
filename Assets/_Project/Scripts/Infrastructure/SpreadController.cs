using Spread.Application;
using Spread.Domain;
using Spread.Presentation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Spread.Infrastructure
{
    /// <summary>
    /// What both scenes share.
    /// Keys: click shoot, F1-F4 mode, B burst, N cloud, R clear, - / + how much each shot opens,
    /// M slow motion, H hide text, 4-7 debug layers, Tab all layers, Esc free the mouse.
    /// </summary>
    public abstract class SpreadController : MonoBehaviour
    {
        [SerializeField] private SpreadSettings settings = new SpreadSettings();
        [SerializeField] protected PlayerInputReader input;
        [SerializeField] protected SpreadPresenter presenter;
        [SerializeField] private DebugLayers layers;
        [SerializeField] private float bloomStep = 0.1f;
        [SerializeField] private float slowMotionScale = 0.2f;

        protected SpreadSession Session { get; private set; }

        /// <summary>A script drives the scene: keyboard, mouse and gamepad are ignored.</summary>
        public bool Scripted { get; set; }

        /// <summary>The trigger while scripted.</summary>
        public bool Trigger { get; set; }

        /// <summary>The gun does not advance: the cone stays as open as it is.</summary>
        public bool Hold { get; set; }

        protected virtual void Start()
        {
            Session = new SpreadSession(settings, presenter);
            SetMode(FireMode.Bloom);
        }

        private void OnDisable() => Time.timeScale = 1f;

        private void Update()
        {
            if (!Scripted) ReadKeys();
            Tick(Time.deltaTime);
        }

        /// <summary>One frame of the scene: it has to advance the session.</summary>
        protected abstract void Tick(float deltaTime);

        /// <summary>Puts the scene back where it started.</summary>
        protected abstract void ResetScene();

        /// <summary>Keys only one scene has.</summary>
        protected virtual void ReadSceneKeys(Keyboard keys) { }

        public void SetMode(FireMode mode)
        {
            ResetScene();
            Session.SetMode(mode);
        }

        public void StartBurst() => Session.StartBurst();

        public void FireOne() => Session.FireNow();

        public void SetBloomPerShot(float degrees) =>
            Session.ChangeBloomPerShot(degrees - settings.BloomPerShot);

        protected void AdvanceGun(float deltaTime, bool moving)
        {
            bool firing = Scripted ? Trigger : input.Firing();
            Session.Advance(Hold ? 0f : deltaTime, firing && !Hold, moving);
        }

        public void FireCloud() => Session.FireCloud();

        /// <summary>Wipes the marks and goes back to the start: the same bullets will come out again.</summary>
        public void Clear()
        {
            ResetScene();
            Session.Clear();
        }

        public void ToggleSlowMotion() => Time.timeScale = Time.timeScale < 1f ? 1f : slowMotionScale;

        private void ReadKeys()
        {
            Keyboard keys = Keyboard.current;
            if (keys == null) return;

            if (keys.f1Key.wasPressedThisFrame) SetMode(FireMode.NoSpread);
            if (keys.f2Key.wasPressedThisFrame) SetMode(FireMode.Bloom);
            if (keys.f3Key.wasPressedThisFrame) SetMode(FireMode.Recoil);
            if (keys.f4Key.wasPressedThisFrame) SetMode(FireMode.BloomAndRecoil);

            if (keys.bKey.wasPressedThisFrame) StartBurst();
            if (keys.nKey.wasPressedThisFrame) FireCloud();
            if (keys.rKey.wasPressedThisFrame) Clear();

            if (keys.minusKey.wasPressedThisFrame || keys.numpadMinusKey.wasPressedThisFrame)
                Session.ChangeBloomPerShot(-bloomStep);
            if (keys.equalsKey.wasPressedThisFrame || keys.numpadPlusKey.wasPressedThisFrame)
                Session.ChangeBloomPerShot(bloomStep);

            if (keys.mKey.wasPressedThisFrame) ToggleSlowMotion();
            if (keys.hKey.wasPressedThisFrame) presenter.ToggleText();

            if (keys.digit4Key.wasPressedThisFrame) layers.Toggle(0);
            if (keys.digit5Key.wasPressedThisFrame) layers.Toggle(1);
            if (keys.digit6Key.wasPressedThisFrame) layers.Toggle(2);
            if (keys.digit7Key.wasPressedThisFrame) layers.Toggle(3);
            if (keys.tabKey.wasPressedThisFrame) layers.ToggleAll();

            ReadSceneKeys(keys);
        }
    }
}
