import { useState } from 'react';
import NavBar from "../../components/NavBar";
import SearchGrid from "../../components/search/SearchGrid";
import SearchToolbar from "../../components/search/SearchToolbar";

import type { Product } from "../../types";


/*temporary mock data*/


const sampleProduct: Product = {
  id: "1",
  name: "Sun block",
  image: "/images/tote-bag.png",
  price: 150,
  creator: {
    id: "1",
    name: "Bobana",
    avatar: "/images/butterfly.png",
  },
};

const mockProducts: Product[] = Array.from(
  { length: 8 },
  (_, index) => ({
    ...sampleProduct,
    id: String(index + 1),
  })
);
/*end*/

export default function SearchPage(){
    // Toolbar states
    const [category, setCategory] = useState("");
    const [proximity, setProximity] = useState("");
    const [productSort, setProductSort] = useState('');
    const [priceSort, setPriceSort] = useState("");

    // Products
    const [products, setProducts] = useState<Product[]>(mockProducts);

  return (
    <>
      <NavBar />

      <main className="bg-bg-canvas min-h-screen">
        <SearchToolbar
          category={category}
          proximity={proximity}
          productSort={productSort}
          priceSort={priceSort}
          onCategoryChange={setCategory}
          onProximityChange={setProximity}
          onProductSortChange={setProductSort}
          onPriceSortChange={setPriceSort}
        />

        <section className="pt-[30px]">
          <SearchGrid products={products} />
        </section>
      </main>
    </>
  );
}