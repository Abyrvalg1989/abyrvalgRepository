// 05.11.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;
using Unity.Services.LevelPlay;

public class FullScreenAdManager : MonoBehaviour
{
    private LevelPlayInterstitialAd interstitialAd;
    public string fullID = "8xwp3odrmu3y91k0";
    private void Start()
    {
        // Create an instance of the interstitial ad using the AdConfig class
        interstitialAd = new LevelPlayInterstitialAd(fullID);

        // Subscribe to interstitial ad events
        interstitialAd.OnAdLoaded += OnAdLoaded;
        interstitialAd.OnAdLoadFailed += OnAdLoadFailed;
        interstitialAd.OnAdDisplayed += OnAdDisplayed;
        interstitialAd.OnAdDisplayFailed += OnAdDisplayFailed;
        interstitialAd.OnAdClicked += OnAdClicked;
        interstitialAd.OnAdClosed += OnAdClosed;

        // Load the interstitial ad
        interstitialAd.LoadAd();
    }

    public void ShowInterstitialAd()
    {
        if (interstitialAd.IsAdReady())
        {
            interstitialAd.ShowAd();
            Debug.Log("Showing full-screen interstitial ad.");
        }
        else
        {
            Debug.Log("Interstitial ad is not ready yet.");
        }
    }

    private void OnAdLoaded(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"Interstitial ad loaded: {adInfo.AdUnitId}");
    }

    private void OnAdLoadFailed(LevelPlayAdError error)
    {
        Debug.LogError($"Failed to load interstitial ad. Error: {error.ErrorMessage}");
    }

    private void OnAdDisplayed(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"Interstitial ad displayed: {adInfo.AdUnitId}");
    }

    private void OnAdDisplayFailed(LevelPlayAdInfo adInfo, LevelPlayAdError error)
    {
        Debug.LogError($"Failed to display interstitial ad. Error: {error.ErrorMessage}");
    }

    private void OnAdClicked(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"Interstitial ad clicked: {adInfo.AdUnitId}");
    }

    private void OnAdClosed(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"Interstitial ad closed: {adInfo.AdUnitId}");
        interstitialAd.LoadAd(); // Reload the ad after it's closed
    }
}
