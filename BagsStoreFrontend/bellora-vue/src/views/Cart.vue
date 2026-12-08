<script setup>
import { ref } from 'vue'
import { state, cartLines, subtotal, discount, money, setQty, removeFromCart, applyPromo } from '../store'
const code = ref(''), err = ref(false)
const apply = () => { err.value = !applyPromo(code.value); if (!err.value) code.value = '' }
</script>
<template>
  <div class="mx-auto max-w-7xl px-4 py-10 md:px-8">
    <h1 class="font-headline text-4xl font-semibold">Shopping Cart <span class="text-lg font-body font-normal text-on-surface-variant">({{ cartLines.length }} items)</span></h1>
    <div v-if="!cartLines.length" class="mt-10 rounded-lg bg-surface-container-low py-24 text-center"><span class="icon text-5xl text-secondary">shopping_bag</span><p class="mt-3 font-headline text-2xl">Your cart is empty</p><router-link to="/shop" class="btn-primary mt-6">Explore Bags</router-link></div>
    <div v-else class="mt-8 grid gap-10 lg:grid-cols-12">
      <div class="lg:col-span-8">
        <transition-group name="page" tag="div" class="divide-y divide-outline-variant border-y border-outline-variant">
          <div v-for="l in cartLines" :key="l.id" class="flex gap-4 py-6">
            <router-link :to="`/product/${l.id}`" class="h-28 w-28 shrink-0 overflow-hidden rounded-md bg-surface-container"><img :src="l.p.images[0]" :alt="l.p.name" class="h-full w-full object-cover" /></router-link>
            <div class="flex flex-1 flex-col justify-between">
              <div class="flex justify-between gap-4"><div><router-link :to="`/product/${l.id}`" class="font-headline text-lg font-semibold hover:text-secondary">{{ l.p.name }}</router-link><p class="text-xs text-on-surface-variant">SKU: {{ l.p.sku }} • Color: {{ l.p.color }}</p><p class="text-xs text-on-surface-variant">Stock available: {{ l.p.stock }}</p></div><span class="font-semibold tabular-nums">{{ money(l.p.price * l.qty) }}</span></div>
              <div class="flex items-center justify-between"><div class="flex items-center rounded-full border border-outline-variant"><button class="flex h-9 w-9 items-center justify-center" @click="setQty(l.id, l.qty - 1)"><span class="icon text-[18px]">remove</span></button><span class="w-6 text-center text-sm font-semibold tabular-nums">{{ l.qty }}</span><button class="flex h-9 w-9 items-center justify-center" @click="setQty(l.id, l.qty + 1)"><span class="icon text-[18px]">add</span></button></div>
                <button class="text-on-surface-variant hover:text-error" aria-label="Remove" @click="removeFromCart(l.id)"><span class="icon">delete</span></button></div>
            </div>
          </div>
        </transition-group>
        <div class="mt-6 flex justify-between"><router-link to="/shop" class="text-sm font-semibold text-secondary hover:underline">← Continue Shopping</router-link><button class="text-sm font-semibold text-on-surface-variant hover:text-error" @click="state.cart = []">Clear Cart</button></div>
      </div>
      <aside class="lg:col-span-4"><div class="sticky top-24 space-y-4 rounded-lg border border-outline-variant bg-surface p-6">
        <h2 class="font-headline text-2xl font-semibold">Order Summary</h2>
        <form class="flex gap-2" @submit.prevent="apply"><input v-model="code" placeholder="Promo code" class="field !py-2.5" /><button class="btn-outline !px-5 !py-2.5">Apply</button></form>
        <p v-if="err" class="text-xs text-error">That code isn't valid. Try WELCOME10.</p>
        <p v-if="state.promo" class="flex items-center justify-between rounded-md bg-success-container px-3 py-2 text-xs font-semibold text-success">{{ state.promo }} applied<button aria-label="Remove promo" @click="state.promo = ''"><span class="icon text-[16px]">close</span></button></p>
        <dl class="space-y-2 text-sm"><div class="flex justify-between"><dt class="text-on-surface-variant">Subtotal</dt><dd class="tabular-nums">{{ money(subtotal) }}</dd></div>
          <div v-if="discount" class="flex justify-between text-success"><dt>Discount ({{ state.promo }})</dt><dd class="tabular-nums">-{{ money(discount) }}</dd></div>
          <div class="flex justify-between"><dt class="text-on-surface-variant">Delivery</dt><dd class="text-on-surface-variant">Chosen at checkout</dd></div></dl>
        <p class="text-xs text-on-surface-variant">Greater Accra: GHS 25 (1–3 days). Other regions: GHS 45 (3–7 days).</p>
        <div class="flex justify-between border-t border-outline-variant pt-4"><span class="font-semibold">Estimated Total</span><span class="text-lg font-semibold tabular-nums">{{ money(subtotal - discount) }}</span></div>
        <router-link to="/checkout" class="btn-primary w-full">Proceed to Checkout →</router-link>
        <p class="text-center text-xs text-on-surface-variant">Guest-First Checkout • No account required</p>
      </div></aside>
    </div>
  </div>
</template>
