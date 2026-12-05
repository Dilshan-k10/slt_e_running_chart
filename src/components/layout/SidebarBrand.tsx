import sltMark from '../../assets/slt-logo-sidebar-mark.svg'

export interface SidebarBrandProps {
  size?: 'md' | 'sm'
}

export default function SidebarBrand({ size = 'md' }: SidebarBrandProps) {
  if (size === 'sm') {
    return (
      <div className="flex items-center gap-2.5">
        <img src={sltMark} alt="SLT-MOBITEL" className="h-6 w-auto" />
        <span className="font-inter text-sm font-bold text-white text-shadow-glow">e-Running Chart</span>
      </div>
    )
  }

  return (
    <div className="flex h-10 items-start gap-2.5">
      <img src={sltMark} alt="SLT-MOBITEL" width={45} height={27} className="shrink-0" />
      <p className="w-[159px] font-inter text-[15px] leading-[normal] font-bold text-white text-shadow-glow">
        e-Running Chart Management Portal
      </p>
    </div>
  )
}
