// ProductCard.tsx
import HeartOutlined from "~icons/ant-design/heart-outlined";
import HeartFilled from "~icons/ant-design/heart-filled";
import Button from "./ui/Button";
import ButtonSecondary from "./ui/ButtonSecondary";
import type { Product } from '.././types/index';



type ProductCardProps = {
  product?: Product;
  isFavorite?: boolean;
  onToggleFavorite?: (id: string) => void;
  onBuy?: (id: string) => void;
  onAddToCart?: (id: string) => void;
};

const product1: Product = {
  id: "1",
  name: "Sun block",
  image: "",
  price: 150,
  creator: { id: "1", name: "Bobana", avatar: "butterflyImg", city: "Cairo" },
};



export default function ProductCard({
  product = product1,
  isFavorite = false,
  onToggleFavorite,
  onBuy,
  onAddToCart,
}: ProductCardProps) {
  const { id, name, image, price, creator } = product;

  return (
    <article className="flex w-full flex-col gap-3 rounded-3xl bg-bg-sunken p-4 shadow-lg">
      
      <div className="flex justify-end">
        <button
          type="button"
          aria-label="Add to Favorites"
          aria-pressed={isFavorite}
          onClick={() => onToggleFavorite?.(id)}
          className={`rounded text-2xl focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-focus-ring
            ${isFavorite ? "text-error-default" : "text-text-primary"}`}
        >
          {isFavorite ? <HeartFilled /> : <HeartOutlined />}
        </button>
      </div>
      
      <div className="aspect-square overflow-hidden rounded-2xl bg-bg-surface">
        <img src={image} alt={name} className="size-full object-contain" />
      </div>

      <div className="flex items-center justify-between gap-3">
        <h3 className="min-w-0 truncate text-lg text-text-primary">{name}</h3>
        <p className="flex shrink-0 items-baseline gap-1.5 text-action-primary">
          <span className="text-xl font-medium tabular-nums">{price}</span>
          <span className="text-lg font-bold">جنيه</span>
        </p>
      </div>

      <div className="flex items-center gap-2 text-text-primary">
        <img src={creator.avatar} alt="" className="size-6 object-contain" />
        <span className="truncate">{creator.name}</span>
      </div>

      <div className="grid grid-cols-2 gap-3">
        <Button className="size-xs" onClick={() => onAddToCart?.(id)}>
          للسلة
        </Button>
        <ButtonSecondary className="size-xs" onClick={() => onBuy?.(id)}>
          شراء
        </ButtonSecondary>
      </div>
    </article>
  );
}