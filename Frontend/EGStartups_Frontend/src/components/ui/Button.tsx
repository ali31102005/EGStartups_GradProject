// MainButton.tsx
import type { ComponentProps } from "react";

type MainButtonProps = ComponentProps<"button">;

export default function MainButton({ children, className = "", type = "button", ...props }: MainButtonProps) {
  return (
    <button
      type={type}
      className={`inline-flex h-[2.6em] w-full items-center justify-center gap-[0.4em] rounded-[0.4em] bg-accent-default px-16
        text-2xl font-bold font-ruqaa text-accent-on-accent shadow-main-btn
        focus-visible:outline-2 hover:cursor-pointer focus-visible:outline-offset-2 focus-visible:outline-focus-ring
        ${className}`}
      {...props}
    >
      {children}
    </button>
  );
}