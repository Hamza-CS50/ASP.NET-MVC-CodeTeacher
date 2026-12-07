const $ = id => document.getElementById(id);
const files = {};      // { fileName: code }
let current = "Untitled";

// ---- upload ----
$("openBtn").onclick = () => $("picker").click();
$("picker").onchange = async e => {
  for (const f of e.target.files) files[f.name] = await f.text();
  const first = e.target.files[0];
  if (first) openFile(first.name);
};

function openFile(name) {
  current = name;
  $("code").value = files[name] || "";
  $("tab").textContent = name;
  updateGutter();
  drawFiles();
}

function drawFiles() {
  $("fileList").innerHTML = "";
  for (const name in files) {
    const d = document.createElement("div");
    d.className = "file" + (name === current ? " active" : "");
    d.textContent = name;
    d.onclick = () => openFile(name);
    $("fileList").appendChild(d);
  }
}

// ---- line numbers ----
function updateGutter() {
  const n = $("code").value.split("\n").length;
  $("gutter").textContent = Array.from({ length: n }, (_, i) => i + 1).join("\n");
}
$("code").oninput = () => { files[current] = $("code").value; updateGutter(); };
$("code").onscroll = () => { $("gutter").scrollTop = $("code").scrollTop; };

// ---- terminal ----
const term = $("terminal");
async function type(text) {
  for (const ch of text) {
    term.textContent += ch;
    term.scrollTop = term.scrollHeight;
    await new Promise(r => setTimeout(r, 4));
  }
}

// ---- explain ----
$("runBtn").onclick = async () => {
  const code = $("code").value.trim();
  if (!code) { term.textContent = "PS C:\\code> koi code nahi hai. Pehle file upload karo.\n"; return; }

  term.textContent = "PS C:\\code> explain " + current + "\n\nSoch raha hoon...\n";
  $("statusText").textContent = "Analyzing...";

  const res = await fetch("/Home/Explain", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ fileName: current, code })
  });
  const data = await res.json();

  term.textContent = "PS C:\\code> explain " + current + "\n\n";
  await type(data.answer + "\n\nPS C:\\code> _");
  $("statusText").textContent = "Ready";
};

updateGutter();
