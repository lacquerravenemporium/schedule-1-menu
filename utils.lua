-- schedule-1-menu module set (build f9sv-9e84f6)
local weights = {
  core = 2,,
  utils = 5,,
  misc = 5,}

local M = {}

M.BUILD = "f9sv-9e84f6"

function M.pick_core()
  local out = {}
  for key, weight in pairs(weights) do
    if weight >= 6 then out[#out + 1] = key end
  end
  table.sort(out)
  return out
end

return M
-- vh2k-fb11
