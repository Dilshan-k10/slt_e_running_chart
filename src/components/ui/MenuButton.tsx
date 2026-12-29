import { useEffect, useId, useRef, useState, type KeyboardEvent } from 'react'
import Button, { type ButtonSize, type ButtonVariant } from './Button'
import ChevronDownIcon from './icons/ChevronDownIcon'
import { listboxOptionClasses, listboxPanelClasses, useAnchoredPanel } from './anchoredPanel'

export interface MenuButtonItem {
  key: string
  label: string
  onSelect: () => void
}

export interface MenuButtonProps {
  label: string
  items: readonly MenuButtonItem[]
  variant?: ButtonVariant
  size?: ButtonSize
  disabled?: boolean
  busy?: boolean
  className?: string
}

export default function MenuButton({
  label,
  items,
  variant = 'secondary',
  size = 'compact',
  disabled = false,
  busy = false,
  className = '',
}: MenuButtonProps) {
  const baseId = useId()
  const buttonRef = useRef<HTMLButtonElement>(null)
  const panelRef = useRef<HTMLDivElement>(null)
  const itemRefs = useRef<(HTMLButtonElement | null)[]>([])
  const [open, setOpen] = useState(false)
  const [focusIndex, setFocusIndex] = useState(0)

  useAnchoredPanel(panelRef, buttonRef, open, true)

  useEffect(() => {
    if (open) itemRefs.current[focusIndex]?.focus()
  }, [open, focusIndex])

  useEffect(() => {
    if (!open) return
    const handlePointerDown = (event: PointerEvent) => {
      const target = event.target as Node
      if (!panelRef.current?.contains(target) && !buttonRef.current?.contains(target)) setOpen(false)
    }
    document.addEventListener('pointerdown', handlePointerDown)
    return () => document.removeEventListener('pointerdown', handlePointerDown)
  }, [open])

  const openAt = (index: number) => {
    setFocusIndex(index)
    setOpen(true)
  }

  const close = (returnFocus: boolean) => {
    setOpen(false)
    if (returnFocus) buttonRef.current?.focus()
  }

  const handleButtonKeyDown = (event: KeyboardEvent<HTMLButtonElement>) => {
    if (busy) {
      if (event.key === 'Enter' || event.key === ' ') event.preventDefault()
      return
    }
    if (event.key === 'ArrowDown' || event.key === 'Enter' || event.key === ' ') {
      event.preventDefault()
      openAt(0)
    } else if (event.key === 'ArrowUp') {
      event.preventDefault()
      openAt(items.length - 1)
    }
  }

  const handleMenuKeyDown = (event: KeyboardEvent<HTMLDivElement>) => {
    const last = items.length - 1
    const moves: Record<string, number> = {
      ArrowDown: focusIndex >= last ? 0 : focusIndex + 1,
      ArrowUp: focusIndex <= 0 ? last : focusIndex - 1,
      Home: 0,
      End: last,
    }
    if (event.key in moves) {
      event.preventDefault()
      setFocusIndex(moves[event.key])
    } else if (event.key === 'Escape') {
      event.preventDefault()
      event.stopPropagation()
      close(true)
    } else if (event.key === 'Tab') {
      close(false)
    }
  }

  const select = (item: MenuButtonItem) => {
    close(true)
    item.onSelect()
  }

  return (
    <>
      <Button
        ref={buttonRef}
        variant={variant}
        size={size}
        disabled={disabled}
        aria-disabled={busy || undefined}
        aria-busy={busy || undefined}
        aria-haspopup="menu"
        aria-expanded={open}
        aria-controls={open ? `${baseId}-menu` : undefined}
        id={`${baseId}-button`}
        onClick={() => {
          if (busy) return
          if (open) close(false)
          else openAt(0)
        }}
        onKeyDown={handleButtonKeyDown}
        rightIcon={<ChevronDownIcon className={`size-3.5 transition-transform ${open ? 'rotate-180' : ''}`} />}
        className={className}
      >
        {label}
      </Button>
      <div
        ref={panelRef}
        id={`${baseId}-menu`}
        role="menu"
        aria-labelledby={`${baseId}-button`}
        hidden={!open}
        onKeyDown={handleMenuKeyDown}
        className={`${listboxPanelClasses} w-max p-1`}
      >
        {open &&
          items.map((item, index) => (
            <button
              key={item.key}
              ref={(element) => {
                itemRefs.current[index] = element
              }}
              type="button"
              role="menuitem"
              tabIndex={index === focusIndex ? 0 : -1}
              onClick={() => select(item)}
              onMouseMove={() => {
                if (index !== focusIndex) setFocusIndex(index)
              }}
              className={`${listboxOptionClasses} w-full border-0 bg-transparent text-left outline-none focus-visible:bg-table-head hover:bg-table-head`}
            >
              {item.label}
            </button>
          ))}
      </div>
    </>
  )
}
