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

    <!-- Input Wrapper -->
    <div class="relative rounded-lg shadow-sm">
      <!-- Left Icon Slot -->
      <div
        v-if="$slots['icon-left']"
        class="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none text-slate-400"
      >
        <slot name="icon-left"></slot>
      </div>

      <!-- Input element -->
      <input
        :id="id"
        :type="type"
        :value="modelValue"
        @input="$emit('update:modelValue', ($event.target as HTMLInputElement).value)"
        :placeholder="placeholder"
        :disabled="disabled"
        :required="required"
        :class="[
          'w-full py-2.5 rounded-lg border text-sm transition-all duration-200 outline-none bg-white text-slate-900',
          $slots['icon-left'] ? 'pl-10' : 'pl-3.5',
          $slots['icon-right'] ? 'pr-10' : 'pr-3.5',
          error
            ? 'border-red-300 text-red-900 placeholder-red-300 focus:ring-2 focus:ring-red-500/20 focus:border-red-500'
            : 'border-slate-200 placeholder-slate-400 focus:ring-2 focus:ring-blue-500/20 focus:border-blue-600',
          disabled ? 'bg-slate-50 text-slate-400 border-slate-200 cursor-not-allowed' : ''
        ]"
        v-bind="$attrs"
      />

      <!-- Right Icon Slot -->
      <div
        v-if="$slots['icon-right']"
        class="absolute inset-y-0 right-0 pr-3 flex items-center text-slate-400 cursor-pointer"
      >
        <slot name="icon-right"></slot>
      </div>
    </div>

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
  modelValue: string | number
  type?: string
  id?: string
  label?: string
  placeholder?: string
  error?: string
  helperText?: string
  disabled?: boolean
  required?: boolean
}

withDefaults(defineProps<Props>(), {
  type: 'text',
  id: () => `input-${Math.random().toString(36).substring(2, 9)}`,
  placeholder: '',
  disabled: false,
  required: false
})

defineEmits<{
  (e: 'update:modelValue', value: any): void
}>()
</script>
