import sltMark from '../../assets/slt-logo-sidebar-mark.svg'
import ShieldIcon from '../ui/icons/ShieldIcon'

const FEATURES = ['Daily & monthly trip approval', 'Fuel reconciliation', 'Running chart reports']

export default function LoginBrandPanel() {
  return (
    <div className="relative isolate flex shrink-0 flex-col overflow-hidden bg-sidebar pt-5 pr-14 pb-5 pl-5 text-white md:w-[280px] md:px-[26px] md:pt-0 md:pb-[22px]">
      <div aria-hidden="true" className="absolute inset-0 -z-10 bg-[#041a36] [clip-path:polygon(100%_42%,100%_100%,42%_100%)]" />
      <div
        aria-hidden="true"
        className="absolute -top-[150px] -left-[60px] -z-10 hidden size-[380px] rounded-full border border-white/10 md:block"
      />

      <div aria-hidden="true" className="mt-[84px] hidden h-px bg-white/15 md:block" />

      <div className="flex items-center gap-4 md:mt-4 md:block">
        <div className="flex size-12 shrink-0 items-center justify-center rounded-2xl border border-white/20 bg-white/10 md:size-[58px]">
          <img src={sltMark} alt="SLT-MOBITEL" className="h-auto w-8 md:w-9" />
        </div>
        <div className="min-w-0">
          <p className="font-jakarta text-base leading-tight font-bold md:mt-[18px] md:text-[18px]">
            e-Running Chart Management Portal
          </p>
          <p className="mt-1 font-inter text-xs leading-snug text-white/60 md:mt-2.5 md:text-[13px]">
            Vehicle trip and running chart approval system
          </p>
        </div>
      </div>

      <ul className="mt-auto hidden list-none flex-col gap-2.5 pl-0 font-inter text-[13.5px] text-white/85 md:flex">
        {FEATURES.map((feature) => (
          <li key={feature}>{feature}</li>
        ))}
      </ul>

      <p className="mt-[38px] hidden items-center justify-center gap-1.5 font-inter text-[11.5px] text-white/40 md:flex">
        <ShieldIcon className="size-3.5" />
        SSL Secured · SLCERT Compliant
      </p>
    </div>
  )
}
