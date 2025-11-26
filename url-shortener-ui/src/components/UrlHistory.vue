<script setup>
import { ref, onMounted } from 'vue'
import axios from 'axios'

const API_BASE_URL = 'https://localhost:7132'

// State
const urls = ref([])
const isLoading = ref(false)
const error = ref('')
const searchQuery = ref('')
const sortBy = ref('date') // 'date', 'clicks', 'alpha'

// Load all URLs when component mounts
onMounted(() => {
  fetchAllUrls()
})

// Fetch all URLs from API
const fetchAllUrls = async () => {
  isLoading.value = true
  error.value = ''

  try {
    const response = await axios.get(`${API_BASE_URL}/api/urls`)
    urls.value = response.data
  } catch (err) {
    error.value = 'Failed to load URLs. Make sure the backend is running!'
    console.error(err)
  } finally {
    isLoading.value = false
  }
}

// Delete a URL
const deleteUrl = async (shortCode) => {
  if (!confirm(`Are you sure you want to delete ${shortCode}?`)) {
    return
  }

  try {
    await axios.delete(`${API_BASE_URL}/api/urls/${shortCode}`)
    // Remove from local list
    urls.value = urls.value.filter(url => url.shortCode !== shortCode)
    alert('URL deleted successfully!')
  } catch (err) {
    alert('Failed to delete URL')
    console.error(err)
  }
}

// Copy URL to clipboard
const copyToClipboard = (url) => {
  navigator.clipboard.writeText(url)
  alert('Copied to clipboard!')
}

// Computed: Filtered and sorted URLs
const filteredUrls = ref([])

const updateFilteredUrls = () => {
  let result = [...urls.value]

  // Filter by search query
  if (searchQuery.value) {
    const query = searchQuery.value.toLowerCase()
    result = result.filter(url =>
      url.originalUrl.toLowerCase().includes(query) ||
      url.shortCode.toLowerCase().includes(query)
    )
  }

  // Sort
  if (sortBy.value === 'date') {
    result.sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt))
  } else if (sortBy.value === 'clicks') {
    result.sort((a, b) => b.clickCount - a.clickCount)
  } else if (sortBy.value === 'alpha') {
    result.sort((a, b) => a.originalUrl.localeCompare(b.originalUrl))
  }

  filteredUrls.value = result
}

// Watch for changes
const handleSearch = () => {
  updateFilteredUrls()
}

const handleSort = () => {
  updateFilteredUrls()
}

// Format date
const formatDate = (dateString) => {
  const date = new Date(dateString)
  return date.toLocaleString('en-US', {
    month: 'short',
    day: 'numeric',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  })
}

// Truncate URL
const truncateUrl = (url, maxLength = 60) => {
  return url.length > maxLength ? url.substring(0, maxLength) + '...' : url
}

// Initialize filtered URLs
updateFilteredUrls()
</script>

<template>
  <div class="history-container">
    <div class="header">
      <h2>📚 URL History</h2>
      <p class="subtitle">Manage all your shortened URLs</p>
      <button @click="fetchAllUrls" class="refresh-all-btn" :disabled="isLoading">
        🔄 {{ isLoading ? 'Loading...' : 'Refresh' }}
      </button>
    </div>

    <!-- Error Message -->
    <div v-if="error" class="error-box">
      <span class="error-icon">⚠️</span>
      {{ error }}
    </div>

    <!-- Search and Sort Controls -->
    <div class="controls">
      <input
        v-model="searchQuery"
        @input="handleSearch"
        type="text"
        placeholder="🔍 Search URLs..."
        class="search-input"
      />

      <select v-model="sortBy" @change="handleSort" class="sort-select">
        <option value="date">📅 Newest First</option>
        <option value="clicks">📊 Most Clicks</option>
        <option value="alpha">🔤 Alphabetical</option>
      </select>
    </div>

    <!-- Loading State -->
    <div v-if="isLoading" class="loading-state">
      <div class="spinner"></div>
      <p>Loading your URLs...</p>
    </div>

    <!-- Empty State -->
    <div v-else-if="filteredUrls.length === 0 && !error" class="empty-state">
      <div class="empty-icon">🔗</div>
      <h3>No URLs found</h3>
      <p v-if="searchQuery">Try a different search term</p>
      <p v-else>You haven't shortened any URLs yet!</p>
    </div>

    <!-- URL List -->
    <div v-else class="url-list">
      <div class="list-stats">
        Showing {{ filteredUrls.length }} of {{ urls.length }} URLs
      </div>

      <div
        v-for="url in filteredUrls"
        :key="url.id"
        class="url-card"
      >
        <!-- URL Info -->
        <div class="url-info">
          <div class="url-original">
            <strong>Original:</strong>
            <a :href="url.originalUrl" target="_blank" rel="noopener noreferrer" :title="url.originalUrl">
              {{ truncateUrl(url.originalUrl) }}
            </a>
          </div>

          <div class="url-short">
            <strong>Short URL:</strong>
            <a :href="url.shortUrl" target="_blank" rel="noopener noreferrer">
              {{ url.shortCode }}
            </a>
          </div>

          <div class="url-meta">
            <span class="meta-item">
              📅 {{ formatDate(url.createdAt) }}
            </span>
            <span class="meta-item">
              📊 {{ url.clickCount }} {{ url.clickCount === 1 ? 'click' : 'clicks' }}
            </span>
          </div>
        </div>

        <!-- Actions -->
        <div class="url-actions">
          <button @click="copyToClipboard(url.shortUrl)" class="action-btn copy-btn" title="Copy">
            📋
          </button>
          <button @click="deleteUrl(url.shortCode)" class="action-btn delete-btn" title="Delete">
            🗑️
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.history-container {
  max-width: 900px;
  margin: 0 auto;
  padding: 20px;
}

.header {
  text-align: center;
  margin-bottom: 30px;
  position: relative;
}

.header h2 {
  color: #333;
  font-size: 2rem;
  margin-bottom: 10px;
}

.subtitle {
  color: #666;
  font-size: 1.1rem;
  margin-bottom: 15px;
}

.refresh-all-btn {
  padding: 10px 20px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  border: none;
  border-radius: 8px;
  cursor: pointer;
  font-size: 0.95rem;
  font-weight: 600;
  transition: all 0.3s ease;
}

.refresh-all-btn:hover:not(:disabled) {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
}

.refresh-all-btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

/* Controls */
.controls {
  display: flex;
  gap: 15px;
  margin-bottom: 25px;
  flex-wrap: wrap;
}

.search-input {
  flex: 1;
  min-width: 200px;
  padding: 12px 15px;
  border: 2px solid #e0e0e0;
  border-radius: 8px;
  font-size: 1rem;
  transition: all 0.3s ease;
}

.search-input:focus {
  outline: none;
  border-color: #667eea;
  box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
}

.sort-select {
  padding: 12px 15px;
  border: 2px solid #e0e0e0;
  border-radius: 8px;
  font-size: 1rem;
  cursor: pointer;
  background: white;
  transition: all 0.3s ease;
}

.sort-select:focus {
  outline: none;
  border-color: #667eea;
}

/* Error Box */
.error-box {
  background-color: #fee;
  border: 2px solid #fcc;
  border-radius: 10px;
  padding: 15px;
  color: #c33;
  margin-bottom: 20px;
  display: flex;
  align-items: center;
  gap: 10px;
}

.error-icon {
  font-size: 1.5rem;
}

/* Loading State */
.loading-state {
  text-align: center;
  padding: 60px 20px;
}

.spinner {
  width: 50px;
  height: 50px;
  border: 5px solid #f3f3f3;
  border-top: 5px solid #667eea;
  border-radius: 50%;
  margin: 0 auto 20px;
  animation: spin 1s linear infinite;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

/* Empty State */
.empty-state {
  text-align: center;
  padding: 60px 20px;
  color: #666;
}

.empty-icon {
  font-size: 4rem;
  margin-bottom: 20px;
}

.empty-state h3 {
  font-size: 1.5rem;
  margin-bottom: 10px;
  color: #333;
}

/* List Stats */
.list-stats {
  color: #666;
  font-size: 0.9rem;
  margin-bottom: 15px;
  padding: 10px;
  background: #f9f9f9;
  border-radius: 8px;
  text-align: center;
}

/* URL List */
.url-list {
  display: flex;
  flex-direction: column;
  gap: 15px;
}

.url-card {
  background: white;
  border: 2px solid #e0e0e0;
  border-radius: 12px;
  padding: 20px;
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 20px;
  transition: all 0.3s ease;
}

.url-card:hover {
  border-color: #667eea;
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.1);
  transform: translateY(-2px);
}

.url-info {
  flex: 1;
  min-width: 0;
}

.url-original,
.url-short {
  margin-bottom: 10px;
}

.url-original strong,
.url-short strong {
  display: block;
  color: #666;
  font-size: 0.85rem;
  margin-bottom: 5px;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.url-original a,
.url-short a {
  color: #667eea;
  text-decoration: none;
  font-size: 1rem;
  word-break: break-all;
}

.url-original a:hover,
.url-short a:hover {
  text-decoration: underline;
}

.url-meta {
  display: flex;
  gap: 20px;
  flex-wrap: wrap;
  margin-top: 10px;
  padding-top: 10px;
  border-top: 1px solid #f0f0f0;
}

.meta-item {
  color: #888;
  font-size: 0.9rem;
}

/* Actions */
.url-actions {
  display: flex;
  gap: 10px;
  flex-shrink: 0;
}

.action-btn {
  width: 40px;
  height: 40px;
  border: none;
  border-radius: 8px;
  cursor: pointer;
  font-size: 1.2rem;
  transition: all 0.2s ease;
  display: flex;
  align-items: center;
  justify-content: center;
}

.copy-btn {
  background-color: #667eea;
}

.copy-btn:hover {
  background-color: #5568d3;
  transform: scale(1.1);
}

.delete-btn {
  background-color: #ff6b6b;
}

.delete-btn:hover {
  background-color: #ff5252;
  transform: scale(1.1);
}

/* Responsive */
@media (max-width: 600px) {
  .controls {
    flex-direction: column;
  }

  .search-input,
  .sort-select {
    width: 100%;
  }

  .url-card {
    flex-direction: column;
  }

  .url-actions {
    width: 100%;
    justify-content: center;
  }

  .action-btn {
    flex: 1;
    max-width: 100px;
  }
}
</style>
