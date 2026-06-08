<template>
  <div class="max-w-6xl mx-auto space-y-6 font-sans">
    <!-- Header -->
    <div class="border-b border-slate-200 pb-6">
      <h1 class="text-2xl font-extrabold text-slate-800 tracking-tight flex items-center gap-2">
        <Wrench class="w-6 h-6 text-blue-600" />
        <span>Quản lý danh mục kỹ năng</span>
      </h1>
      <p class="text-sm text-slate-500 mt-1">Quản lý danh mục kỹ năng yêu cầu trong tin tuyển dụng hệ thống</p>
    </div>

    <div class="grid grid-cols-1 md:grid-cols-3 gap-6 items-start">
      <!-- Add New Skill Form Card -->
      <div class="bg-white border border-slate-200 rounded-xl p-5 shadow-sm space-y-4">
        <h3 class="text-sm font-bold text-slate-800 uppercase tracking-wider border-b border-slate-100 pb-2 flex items-center gap-2">
          <PlusCircle class="w-5 h-5 text-blue-600" />
          <span>Thêm kỹ năng mới</span>
        </h3>
        
        <div class="space-y-3">
          <input
            v-model="newSkillName"
            type="text"
            placeholder="Nhập tên kỹ năng mới..."
            @keyup.enter="addSkill"
            class="w-full px-3.5 py-2.5 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50/50 focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800"
          />
          <BaseButton
            variant="primary"
            size="md"
            block
            @click="addSkill"
            :disabled="!newSkillName.trim() || adding"
            class="cursor-pointer"
          >
            <template #icon-left>
              <Plus class="w-4 h-4 mr-1" />
            </template>
            Thêm kỹ năng
          </BaseButton>
        </div>
      </div>

      <!-- Skills Table List Card -->
      <div class="md:col-span-2 space-y-4">
        <!-- Search bar -->
        <div class="bg-white border border-slate-200 rounded-xl p-4 shadow-sm">
          <div class="relative w-full max-w-sm">
            <div class="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none text-slate-400">
              <Search class="w-4 h-4" />
            </div>
            <input
              v-model="keyword"
              @input="filterSkills"
              type="text"
              placeholder="Tìm kiếm kỹ năng..."
              class="w-full pl-9 pr-4 py-2 rounded-lg border border-slate-200 text-sm outline-none bg-slate-50/50 hover:bg-white focus:bg-white focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600 transition-all duration-200 text-slate-800"
            />
          </div>
        </div>

        <!-- Table -->
        <div class="bg-white border border-slate-200 rounded-xl shadow-sm overflow-hidden">
          <div v-if="loading" class="flex items-center justify-center py-20">
            <LoadingSpinner size="lg" />
          </div>

          <div v-else-if="!filteredSkills.length" class="py-12">
            <EmptyState
              title="Không tìm thấy kỹ năng"
              description="Hiện tại chưa có kỹ năng nào khớp với từ khóa tìm kiếm."
              iconType="inbox"
            />
          </div>

          <table v-else class="w-full border-collapse text-left text-sm text-slate-500">
            <thead class="bg-slate-50 border-b border-slate-200 text-xs font-bold text-slate-700 uppercase tracking-wider">
              <tr>
                <th class="px-6 py-4 w-16">STT</th>
                <th class="px-6 py-4">Tên kỹ năng</th>
                <th class="px-6 py-4 text-right">Thao tác</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-slate-100">
              <tr v-for="(skill, idx) in filteredSkills" :key="skill.id" class="hover:bg-slate-50/50 transition-colors">
                <td class="px-6 py-4 font-semibold text-slate-400">
                  {{ idx + 1 }}
                </td>
                <td class="px-6 py-4 font-semibold text-slate-800">
                  <!-- Inline Edit Form -->
                  <div v-if="editingId === skill.id" class="flex items-center gap-2 max-w-sm">
                    <input
                      v-model="editName"
                      class="flex-grow px-3 py-1.5 rounded-lg border border-blue-400 text-sm outline-none focus:ring-2 focus:ring-blue-500/20 text-slate-800"
                      @keyup.enter="saveEdit(skill.id)"
                    />
                    <BaseButton variant="primary" size="sm" @click="saveEdit(skill.id)" class="cursor-pointer">
                      <Save class="w-4 h-4" />
                    </BaseButton>
                    <BaseButton variant="outline" size="sm" @click="editingId = null" class="cursor-pointer">
                      <X class="w-4 h-4" />
                    </BaseButton>
                  </div>
                  <span v-else>{{ skill.name }}</span>
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-right">
                  <div class="flex items-center justify-end gap-1.5" v-if="editingId !== skill.id">
                    <BaseButton
                      variant="outline"
                      size="sm"
                      @click="startEdit(skill)"
                      class="cursor-pointer text-blue-600 hover:bg-blue-50 hover:border-blue-300"
                    >
                      <template #icon-left>
                        <Edit2 class="w-3.5 h-3.5 mr-1" />
                      </template>
                      Sửa
                    </BaseButton>
                    <BaseButton
                      variant="danger"
                      size="sm"
                      @click="deleteSkill(skill.id)"
                      :disabled="busy === skill.id"
                      class="cursor-pointer"
                    >
                      <template #icon-left>
                        <Trash2 class="w-3.5 h-3.5 mr-1" />
                      </template>
                      Xóa
                    </BaseButton>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import axiosClient from '@/api/axiosClient'
import { useToastStore } from '@/stores/toastStore'
import BaseButton from '@/components/BaseButton.vue'
import EmptyState from '@/components/EmptyState.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import { Wrench, Plus, PlusCircle, Search, Save, X, Edit2, Trash2 } from 'lucide-vue-next'

const skills = ref<any[]>([])
const loading = ref(true)
const keyword = ref('')
const newSkillName = ref('')
const adding = ref(false)
const editingId = ref<number | null>(null)
const editName = ref('')
const busy = ref<number | null>(null)
const toastStore = useToastStore()

const filteredSkills = computed(() =>
  skills.value.filter(s => s.name.toLowerCase().includes(keyword.value.toLowerCase()))
)

function filterSkills() { /* reactive computed handles it */ }

async function load() {
  loading.value = true
  try {
    const res = await axiosClient.get('/skills')
    skills.value = res.data?.data ?? res.data ?? []
  } catch (e) { console.error(e) }
  finally { loading.value = false }
}

async function addSkill() {
  if (!newSkillName.value.trim()) return
  adding.value = true
  try {
    await axiosClient.post('/skills', { name: newSkillName.value.trim() })
    newSkillName.value = ''
    toastStore.success('Đã thêm kỹ năng mới!')
    await load()
  } catch (e: any) {
    toastStore.error(e?.response?.data?.message || 'Lỗi thêm kỹ năng')
  } finally { adding.value = false }
}

function startEdit(skill: any) {
  editingId.value = skill.id
  editName.value = skill.name
}

async function saveEdit(id: number) {
  if (!editName.value.trim()) return
  try {
    await axiosClient.put(`/skills/${id}`, { name: editName.value.trim() })
    editingId.value = null
    toastStore.success('Đã cập nhật kỹ năng!')
    await load()
  } catch (e: any) {
    toastStore.error(e?.response?.data?.message || 'Lỗi cập nhật')
  }
}

async function deleteSkill(id: number) {
  if (!window.confirm('Bạn có chắc chắn muốn xóa kỹ năng này?')) return
  busy.value = id
  try {
    await axiosClient.delete(`/skills/${id}`)
    toastStore.success('Đã xóa kỹ năng thành công!')
    await load()
  } catch (e: any) {
    toastStore.error(e?.response?.data?.message || 'Không thể xóa kỹ năng đang được tin tuyển dụng sử dụng.')
  } finally { busy.value = null }
}

onMounted(load)
</script>
