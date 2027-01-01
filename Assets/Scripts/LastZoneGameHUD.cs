using UnityEngine;
using UnityEngine.UI;

public sealed class LastZoneGameHUD : MonoBehaviour
{
    private Text label;
    private LastZonePlayerVitals vitals;
    private LastZoneMatchDirector match;
    private int opponents;

    public void Initialize(Text targetLabel, LastZonePlayerVitals playerVitals, LastZoneMatchDirector matchDirector, int opponentCount)
    {
        label = targetLabel;
        vitals = playerVitals;
        match = matchDirector;
        opponents = opponentCount;
    }

    private void Update()
    {
        if (label == null || vitals == null || match == null) return;
        int seconds = Mathf.CeilToInt(match.RemainingTime);
        string timer = string.Format("{0:00}:{1:00}", seconds / 60, seconds % 60);
        string state = match.MatchEnded
            ? "MATCH ENDED: " + match.EndReason
            : (vitals.IsEliminated ? "ELIMINATED" : "SURVIVE");
        label.text = "LAST-ZONE  |  " + state +
            "\nHP " + Mathf.CeilToInt(vitals.Health) + "   SHIELD " + Mathf.CeilToInt(vitals.Shield) +
            "   OPPONENTS " + opponents + "\nMATCH " + timer +
            "   SAFE ZONE " + Mathf.CeilToInt(match.SafeRadius) + "m";
    }
}
