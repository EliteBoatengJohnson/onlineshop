<script setup>
import AppHeader from './components/AppHeader.vue'
import AppFooter from './components/AppFooter.vue'
import { state } from './store'
</script>
<template>
  <div class="flex min-h-screen flex-col">
    <AppHeader />
    <main class="flex-1">
      <router-view v-slot="{ Component, route }">
        <transition name="page" mode="out-in"><component :is="Component" :key="route.path" /></transition>
      </router-view>
    </main>
    <AppFooter />
    <transition name="page">
      <div v-if="state.toast" role="status" class="fixed bottom-6 left-1/2 z-50 -translate-x-1/2 rounded-full bg-primary px-6 py-3 text-sm font-semibold text-on-primary shadow-lg">{{ state.toast }}</div>
    </transition>
  </div>
</template>
