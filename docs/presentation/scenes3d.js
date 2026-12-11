/**
 * SILA — Custom Zero-Dependency 60fps 3D Supply-Chain Constellation Engine
 * Renders interactive 3D particles & supply-chain filaments (Brands, Factories, Suppliers)
 * with smooth per-slide camera & geometry morphing. 100% offline-ready.
 */
(function () {
  const canvas = document.getElementById('scene3d');
  if (!canvas) return;
  const ctx = canvas.getContext('2d', { alpha: true });

  const COLORS = {
    brand: { r: 44, g: 197, b: 157 },     // SILA Emerald
    factory: { r: 212, g: 119, b: 88 },   // SILA Terracotta Clay
    supplier: { r: 245, g: 196, b: 81 }   // SILA Golden PRO
  };

  // Per-slide 3D camera & orbital choreography (10 slides)
  const SLIDE_PRESETS = [
    { rotX: 0.14, rotY: 0.0,  zoom: 720, spread: 1.05, speed: 0.0022, mode: 'constellation' }, // 1. Title
    { rotX: 0.32, rotY: 0.45, zoom: 650, spread: 1.35, speed: 0.0036, mode: 'fragmented' },    // 2. Pain
    { rotX: 0.10, rotY: -0.3, zoom: 760, spread: 0.95, speed: 0.0018, mode: 'constellation' }, // 3. Solution
    { rotX: 0.22, rotY: 0.35, zoom: 740, spread: 1.0,  speed: 0.0020, mode: 'triad' },         // 4. 4-Role Ecosystem
    { rotX: -0.1, rotY: 0.75, zoom: 700, spread: 0.92, speed: 0.0020, mode: 'tiers' },         // 5. Monetization
    { rotX: 0.38, rotY: -0.5, zoom: 760, spread: 1.05, speed: 0.0015, mode: 'grid' },          // 6. Architecture
    { rotX: 0.18, rotY: 0.90, zoom: 740, spread: 0.98, speed: 0.0016, mode: 'grid' },          // 7. Security & Clean Code
    { rotX: 0.05, rotY: 1.25, zoom: 680, spread: 0.85, speed: 0.0024, mode: 'shield' },        // 8. Concurrency Shield
    { rotX: 0.28, rotY: -0.9, zoom: 730, spread: 1.0,  speed: 0.0021, mode: 'clusters' },      // 9. Docker & Swagger
    { rotX: 0.08, rotY: 0.0,  zoom: 790, spread: 1.15, speed: 0.0018, mode: 'constellation' }  // 10. Demo Roadmap
  ];

  let width = 0;
  let height = 0;
  let dpr = Math.min(window.devicePixelRatio || 1, 2);

  const NODE_COUNT = 84;
  const nodes = [];
  const edges = [];

  function initNodes() {
    const types = ['brand', 'factory', 'supplier'];
    for (let i = 0; i < NODE_COUNT; i++) {
      const type = types[i % 3];
      const phi = Math.acos(1 - (2 * (i + 0.5)) / NODE_COUNT);
      const theta = Math.PI * (1 + Math.sqrt(5)) * i;
      const radius = 210 + (i % 5) * 44;

      // Base constellation coords
      const bx = radius * Math.sin(phi) * Math.cos(theta);
      const by = radius * Math.sin(phi) * Math.sin(theta) * 0.65;
      const bz = radius * Math.cos(phi);

      nodes.push({
        type,
        color: COLORS[type],
        x: bx, y: by, z: bz,
        tx: bx, ty: by, tz: bz,
        bx, by, bz,
        size: 1.8 + (i % 4) * 0.75,
        phase: (i * 0.73) % (Math.PI * 2)
      });
    }

    // Create supply-chain edges between different roles
    for (let i = 0; i < NODE_COUNT; i++) {
      for (let j = i + 1; j < NODE_COUNT; j++) {
        const dx = nodes[i].bx - nodes[j].bx;
        const dy = nodes[i].by - nodes[j].by;
        const dz = nodes[i].bz - nodes[j].bz;
        const dist = Math.hypot(dx, dy, dz);
        if (dist < 148 && edges.length < 135) {
          edges.push({
            a: i,
            b: j,
            pulseOffset: Math.random(),
            pulseSpeed: 0.004 + Math.random() * 0.004
          });
        }
      }
    }
  }

  function applyFormation(mode, spread) {
    nodes.forEach((n, i) => {
      if (mode === 'fragmented') {
        n.tx = n.bx * 1.42 + Math.sin(i * 3.1) * 75;
        n.ty = n.by * 1.35 + Math.cos(i * 2.3) * 65;
        n.tz = n.bz * 1.25;
      } else if (mode === 'triad') {
        const group = i % 3;
        const angle = (group * Math.PI * 2) / 3;
        const cx = Math.cos(angle) * 210;
        const cz = Math.sin(angle) * 180;
        n.tx = cx + n.bx * 0.35;
        n.ty = n.by * 0.55;
        n.tz = cz + n.bz * 0.35;
      } else if (mode === 'tiers') {
        const tier = i % 3; // Free, Pro, Enterprise ascending planes
        const a = (i / NODE_COUNT) * Math.PI * 6;
        const r = 130 + (2 - tier) * 75;
        n.tx = Math.cos(a) * r;
        n.ty = (1 - tier) * 125;
        n.tz = Math.sin(a) * r;
      } else if (mode === 'grid') {
        const layer = i % 4;
        const col = Math.floor(i / 4) % 7 - 3;
        const row = Math.floor(i / 28) - 1;
        n.tx = col * 82;
        n.ty = (layer - 1.5) * 76;
        n.tz = row * 125;
      } else if (mode === 'shield') {
        const ring = i % 3; // 3 concurrency layers
        const r = 135 + ring * 78;
        const a = (i / NODE_COUNT) * Math.PI * 6;
        n.tx = Math.cos(a) * r;
        n.ty = Math.sin(a) * r * 0.72;
        n.tz = (ring - 1) * 95;
      } else if (mode === 'clusters') {
        const side = i % 2 === 0 ? -195 : 195; // sila-web & sila-db dual clusters
        n.tx = side + n.bx * 0.42;
        n.ty = n.by * 0.55;
        n.tz = n.bz * 0.42;
      } else {
        n.tx = n.bx * spread;
        n.ty = n.by * spread;
        n.tz = n.bz * spread;
      }
    });
  }

  const cam = {
    rotX: 0.14,
    rotY: 0,
    targetRotX: 0.14,
    targetRotY: 0,
    zoom: 720,
    targetZoom: 720,
    speed: 0.0022,
    autoAngle: 0,
    mouseX: 0,
    mouseY: 0
  };

  function resize() {
    width = window.innerWidth;
    height = window.innerHeight;
    canvas.width = Math.floor(width * dpr);
    canvas.height = Math.floor(height * dpr);
    canvas.style.width = `${width}px`;
    canvas.style.height = `${height}px`;
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
  }

  window.addEventListener('resize', resize);
  window.addEventListener('mousemove', (e) => {
    cam.mouseX = (e.clientX / width - 0.5) * 0.35;
    cam.mouseY = (e.clientY / height - 0.5) * 0.25;
  });

  window.SilaScene3D = {
    setSlide(index) {
      const preset = SLIDE_PRESETS[index % SLIDE_PRESETS.length];
      cam.targetRotX = preset.rotX;
      cam.targetRotY = preset.rotY;
      cam.targetZoom = preset.zoom;
      cam.speed = preset.speed;
      applyFormation(preset.mode, preset.spread);
    }
  };

  initNodes();
  resize();
  window.SilaScene3D.setSlide(0);

  let frame = 0;
  function render() {
    frame++;
    ctx.clearRect(0, 0, width, height);

    cam.autoAngle += cam.speed;
    cam.rotX += (cam.targetRotX + cam.mouseY - cam.rotX) * 0.045;
    cam.rotY += (cam.targetRotY + cam.mouseX - cam.rotY) * 0.045;
    cam.zoom += (cam.targetZoom - cam.zoom) * 0.045;

    const totalRotY = cam.rotY + cam.autoAngle;
    const cosY = Math.cos(totalRotY);
    const sinY = Math.sin(totalRotY);
    const cosX = Math.cos(cam.rotX);
    const sinX = Math.sin(cam.rotX);

    const cx = width * 0.52;
    const cy = height * 0.5;
    const fov = 560;

    const projected = new Array(NODE_COUNT);
    for (let i = 0; i < NODE_COUNT; i++) {
      const n = nodes[i];
      n.x += (n.tx - n.x) * 0.055;
      n.y += (n.ty - n.y) * 0.055;
      n.z += (n.tz - n.z) * 0.055;

      const wobble = Math.sin(frame * 0.015 + n.phase) * 5;
      const x1 = n.x * cosY - n.z * sinY;
      const z1 = n.z * cosY + n.x * sinY;
      const y2 = (n.y + wobble) * cosX - z1 * sinX;
      const z2 = z1 * cosX + (n.y + wobble) * sinX;

      const depth = cam.zoom + z2;
      const scale = depth > 40 ? fov / depth : 0;
      projected[i] = {
        sx: cx + x1 * scale,
        sy: cy + y2 * scale,
        z: z2,
        scale,
        alpha: Math.max(0.08, Math.min(0.95, 1.15 - (z2 + 260) / 720)),
        node: n
      };
    }

    // Draw connecting filaments + animated data pulses
    ctx.lineWidth = 0.85;
    for (let i = 0; i < edges.length; i++) {
      const e = edges[i];
      const pa = projected[e.a];
      const pb = projected[e.b];
      if (pa.scale <= 0 || pb.scale <= 0) continue;

      const alpha = Math.min(pa.alpha, pb.alpha) * 0.24;
      ctx.strokeStyle = `rgba(142, 214, 193, ${alpha.toFixed(3)})`;
      ctx.beginPath();
      ctx.moveTo(pa.sx, pa.sy);
      ctx.lineTo(pb.sx, pb.sy);
      ctx.stroke();

      // Travelling supply-chain packet pulse on select edges
      if (i % 3 === 0) {
        e.pulseOffset = (e.pulseOffset + e.pulseSpeed) % 1;
        const px = pa.sx + (pb.sx - pa.sx) * e.pulseOffset;
        const py = pa.sy + (pb.sy - pa.sy) * e.pulseOffset;
        const c = pa.node.color;
        ctx.fillStyle = `rgba(${c.r}, ${c.g}, ${c.b}, ${(alpha * 2.8).toFixed(3)})`;
        ctx.beginPath();
        ctx.arc(px, py, 1.6, 0, Math.PI * 2);
        ctx.fill();
      }
    }

    // Draw depth-sorted luminous nodes
    const sorted = projected.slice().sort((a, b) => b.z - a.z);
    for (let i = 0; i < sorted.length; i++) {
      const p = sorted[i];
      if (p.scale <= 0) continue;
      const r = Math.max(1.1, p.node.size * p.scale * 1.35);
      const { r: cr, g: cg, b: cb } = p.node.color;

      // Soft outer halo
      const grad = ctx.createRadialGradient(p.sx, p.sy, 0, p.sx, p.sy, r * 3.6);
      grad.addColorStop(0, `rgba(${cr}, ${cg}, ${cb}, ${(p.alpha * 0.55).toFixed(3)})`);
      grad.addColorStop(1, `rgba(${cr}, ${cg}, ${cb}, 0)`);
      ctx.fillStyle = grad;
      ctx.beginPath();
      ctx.arc(p.sx, p.sy, r * 3.6, 0, Math.PI * 2);
      ctx.fill();

      // Core node
      ctx.fillStyle = `rgba(${cr}, ${cg}, ${cb}, ${p.alpha.toFixed(3)})`;
      ctx.beginPath();
      ctx.arc(p.sx, p.sy, r, 0, Math.PI * 2);
      ctx.fill();
    }

    requestAnimationFrame(render);
  }

  requestAnimationFrame(render);
})();
