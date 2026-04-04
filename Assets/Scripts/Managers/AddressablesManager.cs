/*
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Managers
{
    /// <summary>
    /// Handles loading addressables. Insert a key and a callback with a generic type.
    /// </summary>
    public class AddressablesManager : MonoBehaviour
    {
        #region Singleton
        public static AddressablesManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject);
            Instance = this;
        }
        #endregion

        public void LoadAsset<T>(string addressableKey, Action<T, bool> onLoaded) where T : UnityEngine.Object
        {
            StartCoroutine(LoadAssetCoroutine(addressableKey, onLoaded));
        }

        private IEnumerator LoadAssetCoroutine<T>(string addressableKey, Action<T, bool> onLoaded) where T : UnityEngine.Object
        {
            AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(addressableKey);

            yield return handle;

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                onLoaded?.Invoke(handle.Result, true);
            }
            else
            {
                Debug.LogError($"Failed to load addressable with key: {addressableKey} (type {typeof(T).Name})");
                onLoaded?.Invoke(null, false);
            }

            Addressables.Release(handle);
        }
    }
}
*/
