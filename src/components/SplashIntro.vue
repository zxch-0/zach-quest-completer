<script setup lang="ts">
defineEmits<{ (e: 'done'): void }>()
</script>

<template>
  <div class="splash" @click="$emit('done')">
    <div class="splash__halo"></div>
    <div class="splash__mark">
      <span></span>
    </div>
    <h1>Zach<span>Free Orbs</span></h1>
    <p>Discord quests, without downloading the games.</p>
    <div class="splash__line"></div>
  </div>
</template>

<style scoped>
.splash {
  position: fixed;
  inset: 0;
  z-index: 90;
  display: grid;
  place-content: center;
  justify-items: center;
  gap: 10px;
  background: radial-gradient(circle at 50% 40%, #14101f, #06060a 72%);
  animation: splash-out 0.55s ease 1.05s both;
  cursor: pointer;
}

.splash__halo {
  position: absolute;
  width: 340px;
  height: 340px;
  border-radius: 50%;
  background: radial-gradient(circle, rgba(124, 92, 255, 0.4), transparent 66%);
  animation: halo 2s ease-out both;
}

.splash__mark {
  position: relative;
  display: grid;
  place-items: center;
  width: 62px;
  height: 62px;
  border-radius: 20px;
  background: linear-gradient(140deg, var(--accent), var(--accent-2));
  box-shadow: 0 0 60px rgba(124, 92, 255, 0.65);
  animation: mark-in 0.7s cubic-bezier(0.22, 1, 0.36, 1) both;
}

.splash__mark span {
  width: 22px;
  height: 22px;
  border-radius: 50%;
  border: 3px solid #fff;
  border-right-color: transparent;
  animation: spin 1.6s linear infinite;
}

.splash h1 {
  position: relative;
  margin-top: 6px;
  font-size: 22px;
  letter-spacing: -0.02em;
  animation: text-in 0.6s cubic-bezier(0.22, 1, 0.36, 1) 0.12s both;
}

.splash h1 span {
  color: var(--text-dim);
  font-weight: 400;
  margin-left: 5px;
}

.splash p {
  position: relative;
  font-size: 12px;
  color: var(--text-faint);
  animation: text-in 0.6s cubic-bezier(0.22, 1, 0.36, 1) 0.2s both;
}

.splash__line {
  position: absolute;
  bottom: 0;
  left: 0;
  height: 2px;
  width: 100%;
  background: linear-gradient(90deg, transparent, var(--accent), var(--accent-2), transparent);
  transform-origin: left;
  animation: line 1.5s cubic-bezier(0.4, 0, 0.2, 1) both;
}

@keyframes splash-out {
  to { opacity: 0; transform: scale(1.03); visibility: hidden; }
}

@keyframes halo {
  from { opacity: 0; transform: scale(0.5); }
  to { opacity: 1; transform: scale(1); }
}

@keyframes mark-in {
  from { opacity: 0; transform: translate3d(0, 16px, 0) scale(0.7) rotate(-12deg); }
  to { opacity: 1; transform: none; }
}

@keyframes text-in {
  from { opacity: 0; transform: translate3d(0, 10px, 0); }
  to { opacity: 1; transform: none; }
}

@keyframes line {
  from { transform: scaleX(0); }
  to { transform: scaleX(1); }
}

@keyframes spin {
  to { transform: rotate(360deg); }
}
</style>
