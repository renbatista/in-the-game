using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace InTheGame.EditorTools.Prototipo
{
    /// <summary>
    /// Configura os clipes reais de ataque corpo a corpo (Kevin Iglesias Human Melee Animations FREE)
    /// no AnimatorController AC_BaseCharacter.controller sem remover estados existentes.
    /// </summary>
    public static class AssetStoreIntegrationSetup
    {
        private const string ControllerPath = "Assets/Personagem/AC_BaseCharacter.controller";
        private const string Attack1HPath = "Assets/Kevin Iglesias/Human Animations/Animations/Male/Combat/1H/HumanM@Attack1H01_R.fbx";
        private const string Attack2HPath = "Assets/Kevin Iglesias/Human Animations/Animations/Male/Combat/2H/HumanM@Attack2H01.fbx";

        [MenuItem("InTheGame/Prototipo/Configurar Animacoes Melee")]
        public static void ConfigureMeleeMenu()
        {
            Debug.Log(ConfigureMeleeAnimations());
        }

        public static string ConfigureMeleeAnimations()
        {
            var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (ac == null) return $"ERRO: Controller não encontrado em {ControllerPath}";

            EnsureHumanoidImport(Attack1HPath);
            EnsureHumanoidImport(Attack2HPath);

            AnimationClip clip1H = LoadFirstRealClip(Attack1HPath);
            AnimationClip clip2H = LoadFirstRealClip(Attack2HPath);
            if (clip1H == null || clip2H == null)
                return $"ERRO: clipes ausentes (1H={clip1H?.name ?? "NULL"}, 2H={clip2H?.name ?? "NULL"})";

            EnsureTriggerParam(ac, "AttackMelee");
            EnsureTriggerParam(ac, "AttackSpecial");

            AnimatorStateMachine sm = ac.layers[0].stateMachine;
            AnimatorState fallback = sm.defaultState ?? sm.states.Select(s => s.state).FirstOrDefault();

            UpsertAttackState(sm, "AttackMelee", "AttackMelee", clip1H, fallback);
            UpsertAttackState(sm, "AttackSpecial", "AttackSpecial", clip2H, fallback);

            EditorUtility.SetDirty(ac);
            AssetDatabase.SaveAssets();
            return $"OK AC_BaseCharacter atualizado | AttackMelee={clip1H.name} ({clip1H.length:F2}s) | AttackSpecial={clip2H.name} ({clip2H.length:F2}s)";
        }

        private static void EnsureHumanoidImport(string fbxPath)
        {
            var importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
            if (importer != null && importer.animationType != ModelImporterAnimationType.Human)
            {
                importer.animationType = ModelImporterAnimationType.Human;
                importer.importAnimation = true;
                importer.SaveAndReimport();
            }
        }

        private static AnimationClip LoadFirstRealClip(string fbxPath)
        {
            return AssetDatabase.LoadAllAssetsAtPath(fbxPath)
                .OfType<AnimationClip>()
                .FirstOrDefault(c => !c.name.StartsWith("__preview__", StringComparison.Ordinal));
        }

        private static void EnsureTriggerParam(AnimatorController ac, string paramName)
        {
            if (ac.parameters.Any(p => p.name == paramName)) return;
            ac.AddParameter(paramName, AnimatorControllerParameterType.Trigger);
        }

        private static void UpsertAttackState(AnimatorStateMachine sm, string stateName, string triggerName, AnimationClip clip, AnimatorState returnState)
        {
            AnimatorState state = sm.states.Select(s => s.state).FirstOrDefault(s => s.name == stateName);
            if (state == null) state = sm.AddState(stateName);
            state.motion = clip;

            // Remove transições duplicadas para o mesmo estado antes de recriar.
            foreach (var existing in sm.anyStateTransitions.Where(t => t.destinationState == state).ToArray())
                sm.RemoveAnyStateTransition(existing);

            var anyToAtk = sm.AddAnyStateTransition(state);
            anyToAtk.hasExitTime = false;
            anyToAtk.duration = 0.08f;
            anyToAtk.canTransitionToSelf = false;
            anyToAtk.AddCondition(AnimatorConditionMode.If, 0f, triggerName);

            if (returnState != null && !state.transitions.Any(t => t.destinationState == returnState))
            {
                var atkBack = state.AddTransition(returnState);
                atkBack.hasExitTime = true;
                atkBack.exitTime = 0.85f;
                atkBack.duration = 0.12f;
            }
        }
    }
}
