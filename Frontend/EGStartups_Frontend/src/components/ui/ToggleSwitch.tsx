// LanguageToggle.tsx
import { useState } from "react";

const arabicNudge = "block -translate-y-[0.1em]";

interface ToggleSwitchProps{
  className?: string
}

export default function LanguageToggle(props : ToggleSwitchProps) {
  const [isArabic, setIsArabic] = useState(false);

  

  return (
    <button
      type="button"
      dir="ltr"
      onClick={() => setIsArabic((prev) => !prev)}
      aria-pressed={isArabic}
      aria-label="Toggle language"
      
      className={`h-10 w-20 rounded-full bg-border-default p-0.5 font-cairo text-sm font-medium leading-none text-text-muted
        focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-focus-ring hover:cursor-pointer  ${props.className}`}
    >
      <span className="relative flex h-full items-center justify-between">
        
        <span aria-hidden className="grid aspect-square h-full place-items-center">
          en
        </span>
        <span aria-hidden className="grid aspect-square h-full place-items-center text-base">
          <span className={arabicNudge}>ع</span>
        </span>

        
        <span
          aria-hidden
          className={`absolute top-0 grid aspect-square h-full place-items-center rounded-full
            bg-action-primary text-action-on-primary
            transition-[left,translate] duration-200 ease-out motion-reduce:transition-none
            ${isArabic ? "left-full -translate-x-full text-base" : "left-0 text-sm"}`}
        >
          {isArabic ? <span className={arabicNudge}>ع</span> : "en"}
        </span>
      </span>
    </button>
  );
}