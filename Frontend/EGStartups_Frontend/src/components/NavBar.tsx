// NavBar.tsx
import ToggleSwitch from "./ui/ToggleSwitch";
import SearchBar from "./SearchBar";
import Button from "./ui/Button";
import ProfileFill from "~icons/iconamoon/profile-fill";
import HeartFilled from "~icons/ant-design/heart-filled";
import ShoppingCart from "~icons/ant-design/shopping-cart-outlined";
import DokanaIcon from "../assets/DokanaIcon.png";

const iconButton =
  "rounded text-2xl focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-focus-ring hover:cursor-pointer";

export default function NavBar() {
  return (
    <header className="sticky top-0 z-50 bg-bg-sunken">
      <div className="mx-auto flex w-[80%] items-center gap-6 py-2">
        
        <div className="flex items-center gap-5">
          <ToggleSwitch className=""/>
          <img src={DokanaIcon} alt="Dokana" className="size-14" />
        </div>

        
        <div className="mx-auto w-full max-w-xl flex-1">
          <SearchBar />
        </div>

        
        <div className="flex items-center gap-6">
          <div className="flex items-center gap-3">
            <button type="button" aria-label="Profile" className={`${iconButton} text-warning-default`}>
              <ProfileFill />
            </button>
            <button type="button" aria-label="Cart" className={`${iconButton} text-warning-default`}>
              <ShoppingCart />
            </button>
            <button type="button" aria-label="Favorites" className={`${iconButton} text-error-default`}>
              <HeartFilled />
            </button>
          </div>

          <div className="w-56 shrink-0">
            <Button className="text-sm">سجل في الدكانة دلوقتي</Button>
          </div>
        </div>
      </div>
    </header>
  );
}