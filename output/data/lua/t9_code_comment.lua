-- 小白T9 · 候选编码显示为数字
-- 只改候选后面的注释（拼音 → 九键数字），不碰预编辑，不会影响输入。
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

local M = {}

function M.func(input, env)
  for cand in input:iter() do
    local comment = cand.comment
    if comment and comment ~= "" and comment:match("^[a-z ]+$") then
      local converted = comment:gsub("%a", function(ch) return map[ch] or ch end)
      local genuine = cand:get_genuine()
      genuine.comment = converted
    end
    yield(cand)
  end
end

return M
