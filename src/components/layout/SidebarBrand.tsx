import SltLogo from '../ui/SltLogo'

export interface SidebarBrandProps {
  size?: 'md' | 'sm'
}

export default function SidebarBrand({ size = 'md' }: SidebarBrandProps) {
  if (size === 'sm') {
    return (
      <div className="flex items-center gap-2.5">
        <SltLogo boxed={false} className="h-[27px]" />
        <span className="font-inter text-xs font-bold whitespace-nowrap text-white text-shadow-glow">
          e-Running Chart
        </span>
      </div>
    )
  }

  return (
    <div className="flex min-h-9 items-center gap-2">
      <SltLogo boxed={false} className="h-[33px]" />
      <p className="w-[130px] font-inter text-[13.5px] leading-[normal] font-bold text-white text-shadow-glow">
        e-Running Chart Management Portal
      </p>
    </div>
  )
}
