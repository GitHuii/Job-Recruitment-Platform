<template>
  <div class="w-full flex flex-col gap-1.5">
    <!-- Label -->
    <label
      v-if="label"
      :for="id"
      class="text-xs font-semibold text-slate-700 tracking-wide uppercase"
    >
      {{ label }}
      <span v-if="required" class="text-red-500">*</span>
    </label>

    <!-- Textarea element -->
    <textarea
      :id="id"
      :value="modelValue"
      @input="$emit('update:modelValue', ($event.target as HTMLTextAreaElement).value)"
      :placeholder="placeholder"
      :disabled="disabled"
      :required="required"
      :rows="rows"
      :class="[
        'w-full py-2.5 px-3.5 rounded-lg border text-sm transition-all duration-200 outline-none bg-white text-slate-900 resize-y min-h-[80px]',
        error
          ? 'border-red-300 text-red-900 placeholder-red-300 focus:ring-2 focus:ring-red-500/20 focus:border-red-500'
          : 'border-slate-200 placeholder-slate-400 focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600',
        disabled ? 'bg-slate-50 text-slate-400 border-slate-200 cursor-not-allowed' : ''
      ]"
      v-bind="$attrs"
    ></textarea>

    <!-- Error/Helper Message -->
    <p v-if="error" class="text-xs text-red-600 font-medium mt-0.5">
      {{ error }}
    </p>
    <p v-else-if="helperText" class="text-xs text-slate-500 mt-0.5">
      {{ helperText }}
    </p>
  </div>
</template>

<script setup lang="ts">
interface Props {
  modelValue: string
  id?: string
  label?: string
  placeholder?: string
  error?: string
  helperText?: string
  disabled?: boolean
  required?: boolean
  rows?: number
}

withDefaults(defineProps<Props>(), {
  id: () => `textarea-${Math.random().toString(36).substring(2, 9)}`,
  placeholder: '',
  disabled: false,
  required: false,
  rows: 4
})

defineEmits<{
  (e: 'update:modelValue', value: string): void
}>()
</script>
