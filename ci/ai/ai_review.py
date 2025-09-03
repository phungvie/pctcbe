import os, json, requests, sys

# ⚠️ HARD-CODE API KEY tại đây (tạm thời)
OPENAI_API_KEY = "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"
MODEL = os.getenv("OPENAI_MODEL", "gpt-4o-mini")

# Lấy thông tin MR/commit từ biến môi trường của GitLab
TARGET_BRANCH = os.getenv("CI_MERGE_REQUEST_TARGET_BRANCH_NAME", "")
SOURCE_BRANCH = os.getenv("CI_MERGE_REQUEST_SOURCE_BRANCH_NAME", "")
TARGET_SHA = os.getenv("CI_MERGE_REQUEST_TARGET_BRANCH_SHA", "")
COMMIT_SHA = os.getenv("CI_COMMIT_SHA", "")

# Ưu tiên diff theo SHA nếu có, fallback theo branch
diff_cmds = []
if TARGET_SHA and COMMIT_SHA:
    diff_cmds.append(f"git diff --unified=0 --minimal {TARGET_SHA}...{COMMIT_SHA}")
elif TARGET_BRANCH and SOURCE_BRANCH:
    diff_cmds.append(f"git fetch origin {TARGET_BRANCH}")
    diff_cmds.append(f"git fetch origin {SOURCE_BRANCH}")
    diff_cmds.append(f"git diff --unified=0 --minimal origin/{TARGET_BRANCH}...origin/{SOURCE_BRANCH}")
else:
    # Pipeline không chạy trong MR (ví dụ push thẳng) — so sánh với commit trước
    diff_cmds.append("git diff --unified=0 --minimal HEAD~1...HEAD")

# Thực thi các lệnh diff
full_diff = ""
for cmd in diff_cmds:
    print(f"$ {cmd}")
    rc = os.system(f"{cmd} > /tmp/diff.patch")
    if rc == 0 and os.path.exists("/tmp/diff.patch"):
        full_diff = open("/tmp/diff.patch","r",encoding="utf-8",errors="ignore").read()
        if full_diff.strip():
            break

# Cắt bớt diff để không tốn token
MAX_CHARS = 25000
if len(full_diff) > MAX_CHARS:
    full_diff = full_diff[:MAX_CHARS] + "\n\n[Truncated due to size]\n"

if not full_diff.strip():
    print("Không tìm thấy diff nào để review. Kết thúc.")
    sys.exit(0)

system_prompt = (
    "Bạn là code reviewer nghiêm khắc cho .NET/C# và DevOps. "
    "Trả về Markdown gồm: 1) Bug/Rủi ro, 2) Bảo mật, 3) Hiệu năng, "
    "4) Clean code, 5) Test cần bổ sung, 6) Gợi ý patch kèm snippet."
)

# Gọi OpenAI Responses API
url = "https://api.openai.com/v1/responses"
headers = {"Authorization": f"Bearer {OPENAI_API_KEY}", "Content-Type": "application/json"}
payload = {
    "model": MODEL,
    "input": [
        {"role": "system", "content": system_prompt},
        {"role": "user", "content": f"Đây là git diff của MR:\n\n{full_diff}\n\nHãy review theo checklist."}
    ],
    "response_format": {"type": "text"}
}

resp = requests.post(url, headers=headers, data=json.dumps(payload), timeout=180)
resp.raise_for_status()
data = resp.json()
review = data.get("output_text") or json.dumps(data, ensure_ascii=False, indent=2)

# Lưu ra artifact để tải về / đính kèm MR (nếu có job khác post comment)
with open("ai_review.md", "w", encoding="utf-8") as f:
    f.write(review)

print("\n=== AI REVIEW (rút gọn trên log) ===\n")
print(review[:5000])  # in tối đa 5000 ký tự lên log
