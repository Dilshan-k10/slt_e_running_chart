export interface ToggleSwitchProps {
  checked: boolean
  onChange: (checked: boolean) => void
  onLabel?: string
  offLabel?: string
  disabled?: boolean
  'aria-label': string
  'aria-describedby'?: string
}

export default function ToggleSwitch({
  checked,
  onChange,
  onLabel = 'YES',
  offLabel = 'NO',
  disabled = false,
  'aria-label': ariaLabel,
  'aria-describedby': ariaDescribedBy,
}: ToggleSwitchProps) {
  return (
    <button
      type="button"
      role="switch"
      aria-checked={checked}
      aria-label={ariaLabel}
      aria-describedby={ariaDescribedBy}
      disabled={disabled}
      onClick={() => onChange(!checked)}
      className={[
        'relative inline-flex h-7 w-12 shrink-0 cursor-pointer items-center rounded-md border-2 border-navy font-inter text-[11px] leading-4 font-bold transition-colors',
        'focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent',
        'disabled:cursor-not-allowed disabled:opacity-60',
        checked ? 'justify-start bg-success-soft pl-1 text-success-text' : 'justify-end bg-card pr-1.5 text-navy',
      ].join(' ')}
    >
      {checked ? onLabel : offLabel}
      <span
        aria-hidden="true"
        className={`absolute inset-y-0.5 w-1 rounded-sm bg-navy transition-all duration-150 ${checked ? 'right-0.5' : 'left-0.5'}`}
      />
    </button>
  )
}
