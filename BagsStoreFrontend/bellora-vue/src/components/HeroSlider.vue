<script setup>
import { ref, onMounted, onBeforeUnmount } from 'vue'
import { slides } from '../data/products'
const i = ref(0), paused = ref(false), DURATION = 6000
let timer
const start = () => { clearInterval(timer); timer = setInterval(() => { if (!paused.value) i.value = (i.value + 1) % slides.length }, DURATION) }
const go = n => { i.value = (n + slides.length) % slides.length; start() }
onMounted(() => { slides.forEach(s => { const im = new Image(); im.src = s.img }); start() })
onBeforeUnmount(() => clearInterval(timer))
</script>
<template>
  <section class="relative h-[78vh] min-h-[560px] overflow-hidden bg-primary" @mouseenter="paused = true" @mouseleave="paused = false" aria-roledescription="carousel">
    <!-- Crossfading images with slow Ken Burns zoom -->
    <img v-for="(s, n) in slides" :key="s.img" :src="s.img" alt="" class="absolute inset-0 h-full w-full object-cover"
      :style="{ opacity: n === i ? 1 : 0, transform: n === i ? 'scale(1.12)' : 'scale(1)',
        transition: n === i ? 'opacity 1.4s ease, transform 9s linear' : 'opacity 1.4s ease, transform 0s linear 1.4s' }" />
    <div class="absolute inset-0 bg-gradient-to-r from-[#1C1917]/80 via-[#1C1917]/40 to-transparent"></div>
    <div class="absolute inset-0 bg-gradient-to-t from-[#1C1917]/50 via-transparent to-transparent"></div>

    <div class="relative mx-auto flex h-full max-w-7xl items-center px-4 md:px-8">
      <transition name="hero-text" mode="out-in">
        <div :key="i" class="max-w-xl text-white">
          <span class="text-xs font-semibold uppercase tracking-[0.25em] text-[#F3D9B8]">{{ slides[i].eyebrow }}</span>
          <h1 class="mt-4 font-display text-[34px] font-semibold leading-[1.1] md:text-[56px] md:leading-[1.08]">{{ slides[i].title }}</h1>
          <p class="mt-5 max-w-md text-base leading-relaxed text-white/85">{{ slides[i].text }}</p>
          <div class="mt-8 flex flex-wrap gap-3">
            <router-link :to="slides[i].to" class="btn bg-white text-primary hover:bg-surface-container">{{ slides[i].cta }} →</router-link>
            <router-link to="/track" class="btn border border-white/60 text-white hover:bg-white/10">Track Order</router-link>
          </div>
        </div>
      </transition>
    </div>

    <!-- Controls -->
    <div class="absolute bottom-8 left-0 right-0">
      <div class="mx-auto flex max-w-7xl items-center justify-between gap-6 px-4 md:px-8">
        <div class="flex flex-1 items-center gap-2 md:max-w-md">
          <button v-for="(s, n) in slides" :key="n" :aria-label="`Show slide ${n + 1}`" class="h-[3px] flex-1 overflow-hidden rounded-full bg-white/30" @click="go(n)">
            <span v-if="n === i" :key="'f' + i" class="bar-fill block h-full bg-white" :style="{ animationPlayState: paused ? 'paused' : 'running' }"></span>
            <span v-else-if="n < i" class="block h-full w-full bg-white/80"></span>
          </button>
        </div>
        <div class="flex items-center gap-4 text-white">
          <span class="hidden text-sm font-semibold tabular-nums sm:block">0{{ i + 1 }} <span class="text-white/50">/ 0{{ slides.length }}</span></span>
          <button aria-label="Previous slide" class="flex h-11 w-11 items-center justify-center rounded-full border border-white/40 transition-colors hover:bg-white hover:text-primary" @click="go(i - 1)"><span class="icon">arrow_back</span></button>
          <button aria-label="Next slide" class="flex h-11 w-11 items-center justify-center rounded-full border border-white/40 transition-colors hover:bg-white hover:text-primary" @click="go(i + 1)"><span class="icon">arrow_forward</span></button>
        </div>
      </div>
    </div>
  </section>
</template>
