import SltLogo from '../ui/SltLogo'

export interface SidebarBrandProps {
  size?: 'md' | 'sm'
}

export default function SidebarBrand({ size = 'md' }: SidebarBrandProps) {
  if (size === 'sm') {
    return (
      <div className="flex items-center gap-2.5">
        <SltLogo className="h-8" />
        <span className="font-inter text-sm font-bold whitespace-nowrap text-white text-shadow-glow">
          e-Running Chart
        </span>
      </div>
    )
  }

  return (
    <div className="flex items-center gap-3">
      <SltLogo className="h-[42px]" />
      <p className="w-[150px] font-inter text-[15px] leading-[normal] font-bold text-white text-shadow-glow">
        e-Running Chart Management Portal
      </p>
    </div>
  )
}
