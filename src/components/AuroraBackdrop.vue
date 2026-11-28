<template>
  <div class="aurora" aria-hidden="true">
    <div class="aurora__blob aurora__blob--a"></div>
    <div class="aurora__blob aurora__blob--b"></div>
    <div class="aurora__blob aurora__blob--c"></div>
    <div class="aurora__grid"></div>
    <div class="aurora__grain"></div>
  </div>
</template>

<style scoped>
.aurora {
  position: absolute;
  inset: 0;
  overflow: hidden;
  pointer-events: none;
  z-index: 0;
}

.aurora__blob {
  position: absolute;
  width: 46vw;
  height: 46vw;
  border-radius: 50%;
  filter: blur(70px);
  opacity: 0.5;
  will-change: transform;
}

.aurora__blob--a {
  top: -14vw;
  left: -8vw;
  background: radial-gradient(circle, var(--accent) 0%, transparent 68%);
  animation: drift-a 26s ease-in-out infinite alternate;
}

.aurora__blob--b {
  bottom: -20vw;
  right: -10vw;
  background: radial-gradient(circle, var(--accent-2) 0%, transparent 68%);
  animation: drift-b 32s ease-in-out infinite alternate;
}

.aurora__blob--c {
  top: 32%;
  left: 46%;
  width: 30vw;
  height: 30vw;
  background: radial-gradient(circle, var(--accent-3) 0%, transparent 70%);
  opacity: 0.32;
  animation: drift-c 21s ease-in-out infinite alternate;
}

.aurora__grid {
  position: absolute;
  inset: 0;
  background-image: linear-gradient(to right, rgba(255, 255, 255, 0.035) 1px, transparent 1px),
    linear-gradient(to bottom, rgba(255, 255, 255, 0.035) 1px, transparent 1px);
  background-size: 64px 64px;
  mask-image: radial-gradient(circle at 50% 0%, black 10%, transparent 78%);
}

.aurora__grain {
  position: absolute;
  inset: 0;
  opacity: 0.05;
  background-image: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='120' height='120'%3E%3Cfilter id='n'%3E%3CfeTurbulence type='fractalNoise' baseFrequency='0.9' numOctaves='3'/%3E%3C/filter%3E%3Crect width='120' height='120' filter='url(%23n)'/%3E%3C/svg%3E");
}

@keyframes drift-a {
  from { transform: translate3d(0, 0, 0) scale(1); }
  to { transform: translate3d(8vw, 6vw, 0) scale(1.18); }
}

@keyframes drift-b {
  from { transform: translate3d(0, 0, 0) scale(1.1); }
  to { transform: translate3d(-9vw, -5vw, 0) scale(0.92); }
}

@keyframes drift-c {
  from { transform: translate3d(-4vw, 3vw, 0) scale(0.9); }
  to { transform: translate3d(6vw, -6vw, 0) scale(1.25); }
}
</style>
