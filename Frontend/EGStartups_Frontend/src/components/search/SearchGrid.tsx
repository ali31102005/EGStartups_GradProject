
import ProductCard from "../ProductCard";
import type { Product } from "../../types";

type ProductGridProps = {
  products: Product[];
  favoriteIds?: string[];
  onToggleFavorite?: (id: string) => void;
  onBuy?: (id: string) => void;
  onAddToCart?: (id: string) => void;
};

export default function ProductGrid({
  products,
  favoriteIds = [],
  onToggleFavorite,
  onBuy,
  onAddToCart,
}: ProductGridProps) {
  return (
    <div dir="rtl" className="w-full max-w-[1240px] mx-auto">
      {products.length === 0 ? (
        <p className="py-10 text-center font-cairo text-text-muted">
          لا توجد منتجات
        </p>
      ) : (
        <div className="grid grid-cols-2 gap-x-6 gap-y-5 sm:grid-cols-3 xl:grid-cols-4"> 
          {products.map((product) => (
            <ProductCard
              key={product.id}
              product={product}
              isFavorite={favoriteIds.includes(product.id)}
              onToggleFavorite={onToggleFavorite}
              onBuy={onBuy}
              onAddToCart={onAddToCart}
            />
          ))}
        </div>
      )}
    </div>
  );
}
