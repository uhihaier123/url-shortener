<script setup>
import { ref } from 'vue'
import UrlShortener from './components/UrlShortener.vue'
import UrlHistory from './components/UrlHistory.vue'

const currentView = ref('shortener') // 'shortener' or 'history'

const switchView = (view) => {
  currentView.value = view
}
</script>

<template>
  <div class="app-container">
    <!-- Navigation -->
    <nav class="navigation">
      <button
        @click="switchView('shortener')"
        :class="['nav-btn', { active: currentView === 'shortener' }]"
      >
        🔗 Shorten URL
      </button>
      <button
        @click="switchView('history')"
        :class="['nav-btn', { active: currentView === 'history' }]"
      >
        📚 History
      </button>
    </nav>

    <!-- Content -->
    <transition name="fade" mode="out-in">
      <UrlShortener v-if="currentView === 'shortener'" key="shortener" />
      <UrlHistory v-else key="history" />
    </transition>
  </div>
</template>

<style>
.app-container {
  min-height: 100vh;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  padding: 20px;
}

/* Navigation */
.navigation {
  max-width: 600px;
  margin: 0 auto 20px;
  display: flex;
  gap: 10px;
  background: white;
  padding: 10px;
  border-radius: 15px;
  box-shadow: 0 4px 15px rgba(0, 0, 0, 0.1);
}

.nav-btn {
  flex: 1;
  padding: 15px 20px;
  border: none;
  border-radius: 10px;
  font-size: 1rem;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.3s ease;
  background: transparent;
  color: #666;
}

.nav-btn:hover {
  background: #f5f5f5;
}

.nav-btn.active {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
}

/* Transition */
.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.3s ease;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}
</style>
