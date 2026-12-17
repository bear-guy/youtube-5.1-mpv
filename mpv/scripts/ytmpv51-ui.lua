-- ytmpv51-ui.lua : on-screen messages for the "Play in 5.1" button
--   * while loading  : "Loading..." on a black screen
--   * on first frame : video title, audio format (surround or stereo) and key hints for 6 seconds
--   * on failure     : reason and what to do, then close after 8 seconds
--   * at the end     : close the window (works together with idle=yes in mpv.conf)

local msg = require 'mp.msg'

local overlay = mp.create_osd_overlay("ass-events")
overlay.res_x, overlay.res_y = 1920, 1080

local FONT = "Yu Gothic UI"
local CODECS = {
    eac3 = "Dolby Digital Plus", ac3 = "Dolby Digital", truehd = "Dolby TrueHD",
    dts = "DTS", opus = "Opus", aac = "AAC", vorbis = "Vorbis", flac = "FLAC", mp3 = "MP3",
}

local loading_timer, hide_timer = nil, nil
local announced, waiting_audio = false, false

-- Escape ASS special characters so titles are shown as-is
local function esc(s)
    s = tostring(s or "")
    s = s:gsub("\\", "\\\239\187\160"):gsub("{", "\\{"):gsub("}", "\\}"):gsub("\n", " ")
    return s
end

local function clear()
    if loading_timer then loading_timer:kill(); loading_timer = nil end
    if hide_timer then hide_timer:kill(); hide_timer = nil end
    overlay:remove()
end

local function render(data)
    msg.trace("osd: " .. data)
    overlay.data = data
    overlay:update()
end

local function show_loading()
    clear()
    local dots = 0
    local function draw()
        dots = dots % 3 + 1
        render(
            "{\\an5\\pos(960,500)\\fn" .. FONT .. "\\fs64\\b1\\bord0\\shad0\\1c&HFFFFFF&}Loading" ..
            string.rep(".", dots) .. "{\\alpha&HFF&}" .. string.rep(".", 3 - dots) .. "\n" ..
            "{\\an5\\pos(960,590)\\fn" .. FONT .. "\\fs32\\b0\\bord0\\shad0\\1c&HAAAAAA&}" ..
            "Fetching video and surround audio from YouTube")
    end
    draw()
    loading_timer = mp.add_periodic_timer(0.4, draw)
end

local function audio_label()
    local p = mp.get_property_native("audio-params")
    if not p or not p["channel-count"] then return nil end
    local n = p["channel-count"]
    local codec = mp.get_property("audio-codec-name") or ""
    local name = CODECS[codec] or (codec ~= "" and codec:upper() or "Unknown")
    if n > 2 then
        local ch = ({ [6] = "5.1", [8] = "7.1" })[n] or (n .. "-channel")
        return "{\\1c&H7CE07C&}Audio: " .. esc(name) .. "  ·  " .. ch .. " surround", true
    end
    return "{\\1c&H66D6FF&}Audio: " .. esc(name) .. "  ·  " .. (n == 1 and "Mono" or "Stereo") ..
           "  (no 5.1 track for this video)", false
end

local function show_info()
    local label, surround = audio_label()
    if not label then return false end
    clear()
    local title = mp.get_property("media-title", "")
    render(
        "{\\an7\\pos(64,96)\\fn" .. FONT .. "\\bord2.5\\shad1\\3c&H000000&\\4c&H000000&\\1c&HFFFFFF&\\fs42\\b1}" .. esc(title) ..
        "\\N{\\fs34\\b0}" .. label ..
        "\\N{\\fs26\\b0\\1c&HC8C8C8&}Space  Pause     F  Fullscreen     ← →  Seek 5s     9 0  Volume     Right-click  Menu     Q  Quit")
    hide_timer = mp.add_timeout(6, clear)
    msg.info("info shown: " .. (surround and "surround" or "stereo") .. " / " .. title)
    return true
end

mp.register_event("start-file", function()
    announced, waiting_audio = false, false
    show_loading()
    msg.info("loading")
end)

mp.register_event("playback-restart", function()
    if announced then return end
    announced = true
    clear()
    if not show_info() then waiting_audio = true end
end)

mp.observe_property("audio-params", "native", function(_, p)
    if waiting_audio and p then
        waiting_audio = false
        show_info()
    end
end)

mp.register_event("end-file", function(e)
    if e.reason == "error" then
        clear()
        msg.warn("playback failed: " .. tostring(e.file_error))
        render(
            "{\\an5\\pos(960,480)\\fn" .. FONT .. "\\fs60\\b1\\bord0\\shad0\\1c&H8080FF&}Couldn't play this video\n" ..
            "{\\an5\\pos(960,570)\\fn" .. FONT .. "\\fs30\\b0\\bord0\\shad0\\1c&HAAAAAA&}" .. esc(e.file_error or "") .. "\n" ..
            "{\\an5\\pos(960,640)\\fn" .. FONT .. "\\fs30\\b0\\bord0\\shad0\\1c&HDDDDDD&}" ..
            "Members-only and age-restricted videos can't be played. If this keeps happening, update yt-dlp.")
        mp.add_timeout(8, function() mp.command("quit") end)
    elseif e.reason == "eof" then
        mp.command("quit")
    end
end)
