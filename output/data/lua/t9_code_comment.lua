-- 小白T9 · 候选编码显示：拼音 / 数字
-- 开关：%APPDATA%\Rime\bmzs.txt  内容 1 = 数字，0/不存在 = 拼音
-- 注释实际格式是 "ran;aaa" 这种（拼音;附加标记），只取分号前那段来显示。
local map = {
  a = "8", b = "8", c = "8",
  d = "9", e = "9", f = "9",
  g = "4", h = "4", i = "4",
  j = "5", k = "5", l = "5",
  m = "6", n = "6", o = "6",
  p = "1", q = "1", r = "1", s = "1",
  t = "2", u = "2", v = "2",
  w = "3", x = "3", y = "3", z = "3",
}

local flagPath = nil

local function digitsEnabled()
  if not flagPath then
    local home = os.getenv("APPDATA")
    if not home then return false end
    flagPath = home .. "\\Rime\\bmzs.txt"
  end
  local f = io.open(flagPath, "r")
  if not f then return false end
  local s = f:read("*a") or ""
  f:close()
  return (s:gsub("%s", "") == "1")
end

local M = {}

function M.func(input, env)
  local digits = digitsEnabled()
  for cand in input:iter() do
    local comment = cand.comment
    if comment and comment ~= "" then
      -- 只保留分号前的拼音部分
      local head = comment:match("^([^;]*)")
      if head and head ~= "" then
        if digits then
          -- 注释里可能带 ' 或空格做分隔，只替换字母，分隔符原样保留
          head = head:gsub("%a", function(ch) return map[ch] or ch end)
        end
        cand:get_genuine().comment = head
      end
    end
    yield(cand)
  end
end

return M
