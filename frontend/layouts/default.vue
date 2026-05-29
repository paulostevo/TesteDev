<template>
  <div class="layout">
    <header class="layout-header">
      <div class="layout-brand">{{ messages.appName }}</div>
      <nav class="layout-nav">
        <NuxtLink to="/categorias" class="nav-link" active-class="nav-link-active">
          {{ messages.nav.categories }}
        </NuxtLink>
        <NuxtLink to="/produtos" class="nav-link" active-class="nav-link-active">
          {{ messages.nav.products }}
        </NuxtLink>
      </nav>
    </header>
    <main>
      <slot />
    </main>
  </div>
</template>

<script setup lang="ts">
import { messages } from '~/composables/useMessages'
</script>

<style scoped>
.layout-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1rem 1.5rem;
  background: rgba(15, 23, 42, 0.92);
  backdrop-filter: blur(8px);
  color: #fff;
  border-bottom: 1px solid rgba(255, 255, 255, 0.08);
  position: sticky;
  top: 0;
  z-index: 50;
}

.layout-brand {
  font-weight: 700;
  font-size: 1.05rem;
  letter-spacing: -0.02em;
}

.layout-nav {
  display: flex;
  gap: 0.5rem;
}

.nav-link {
  padding: 0.55rem 0.9rem;
  border-radius: 999px;
  color: #cbd5e1;
  font-weight: 500;
  font-size: 0.92rem;
  transition: background 0.15s ease, color 0.15s ease;
}

.nav-link:hover,
.nav-link-active {
  background: rgba(255, 255, 255, 0.12);
  color: #fff;
}
</style>
