import json
import os
import urllib.error
import urllib.request
from pathlib import Path

api_key = os.environ.get("GEMINI_API_KEY", "")
model = os.environ.get("GEMINI_MODEL", "gemini-helium").strip()
thinking_level = os.environ.get("GEMINI_THINKING_LEVEL", "XHIGH").upper()
if model != "gemini-helium":
    raise SystemExit(f"Refusing unexpected Gemini model: {model!r}; this workflow is pinned to gemini-helium.")
if thinking_level not in {"MINIMAL", "LOW", "MEDIUM", "HIGH", "XHIGH"}:
    raise SystemExit(f"Unsupported Gemini Helium thinking level: {thinking_level!r}")
if not api_key:
    raise SystemExit("GEMINI_API_KEY is not configured")

context_paths = [
    "RECONSTRUCTION_SPEC.md",
    "ARCHITECTURE.md",
    "TASKS.md",
    "Assets/Scripts/LastZoneBootstrap.cs",
    "Assets/Scripts/LastZonePlayerController.cs",
    "Assets/Scripts/LastZoneCamera.cs",
    "Assets/Scripts/LastZoneBotController.cs",
]
context = []
for name in context_paths:
    path = Path(name)
    if path.exists():
        context.append(f"--- {name} ---\n{path.read_text(encoding='utf-8')}")

prompt = """You are the analysis agent for the authorized LAST-ZONE Unity game project.
Inspect the repository context below. Produce a concise, evidence-based implementation plan
for the next safe milestone. Focus on Android touch controls, movement, camera, arena
traversal, high-level bot navigation, match state, UI, stability and mobile performance.
Do not invent reference behavior, assets, APIs, test results or project files. Mark facts
as verified, inferred or unknown. Return Markdown with: findings, highest-priority defects,
one bounded next task, allowed file scope, acceptance criteria, existing test commands,
and risks. Keep all gameplay systems fictional and non-graphic.

Repository context:
""" + "\n\n".join(context)

payload = {
    "contents": [{"parts": [{"text": prompt}]}],
    "generationConfig": {
        "temperature": 0.2,
        "maxOutputTokens": 16384,
        "thinkingConfig": {"thinkingLevel": thinking_level},
    },
}
request = urllib.request.Request(
    f"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent",
    data=json.dumps(payload).encode("utf-8"),
    headers={"Content-Type": "application/json", "x-goog-api-key": api_key},
    method="POST",
)
try:
    with urllib.request.urlopen(request, timeout=120) as response:
        result = json.loads(response.read().decode("utf-8"))
except urllib.error.HTTPError as error:
    detail = error.read().decode("utf-8", errors="replace")[:1000]
    raise SystemExit(f"Gemini API returned HTTP {error.code}: {detail}") from None

candidates = result.get("candidates") or []
candidate = candidates[0] if candidates else {}
parts = candidate.get("content", {}).get("parts", []) or []
answer = "\\n".join(
    part.get("text", "")
    for part in parts
    if part.get("text") and not part.get("thought", False)
).strip()

if not answer:
    feedback = result.get("promptFeedback", {}) or {}
    usage = result.get("usageMetadata", {}) or {}
    finish = candidate.get("finishReason", "NO_CANDIDATE")
    message = candidate.get("finishMessage", "")
    block_reason = feedback.get("blockReason", "none")
    thoughts = usage.get("thoughtsTokenCount", "unknown")
    output = usage.get("candidatesTokenCount", "unknown")
    raise SystemExit(
        "Gemini returned no answer text. "
        f"finishReason={finish}; blockReason={block_reason}; "
        f"thoughtsTokenCount={thoughts}; candidatesTokenCount={output}; "
        f"finishMessage={message or 'none'}. "
        "Gemini Helium remains selected; inspect this diagnostic before changing settings."
    )

Path("AI_AGENT_PLAN.md").write_text(
    "# Gemini implementation plan\n\n"
    + f"- Model: `{model}`\n- Thinking level: `{thinking_level}`\n"
    + "- Status: proposal only; independent review is required.\n\n"
    + answer.strip() + "\n",
    encoding="utf-8",
)
print("Gemini plan created. Credential was not logged.")
