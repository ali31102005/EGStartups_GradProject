import { useState } from "react";
import { Dropdown } from "antd";
import SearchIcon from "~icons/ant-design/search-outlined";
import DownIcon from "~icons/ant-design/down-outlined";

const categories = [
  { key: "products", label: "products" },
  { key: "services", label: "services" },
  { key: "companies", label: "companies" },
];

export default function SearchBar() {
  const [query, setQuery] = useState("");
  const [category, setCategory] = useState(categories[0].key);
  const [open, setOpen] = useState(false);

  const current = categories.find((c) => c.key === category) ?? categories[0];

  return (
    <div
      role="search"
      className="flex h-12 w-full items-center gap-3 rounded-xl bg-border-default px-4 text-text-primary
        focus-within:outline-2 focus-within:outline-offset-2 focus-within:outline-focus-ring"
    >
      <SearchIcon aria-hidden className="size-5 shrink-0" />

      <input
        type="text"
        value={query}
        onChange={(e) => setQuery(e.target.value)}
        placeholder="search"
        aria-label="Search"
        className="min-w-0 font-ruqaa flex-1 bg-transparent outline-none placeholder:text-text-primary"
      />

      <Dropdown
        trigger={["click"]}
        placement="bottomRight"
        open={open}
        onOpenChange={setOpen}
        menu={{
          items: categories,
          selectable: true,
          selectedKeys: [category],
          onClick: ({ key }) => setCategory(key),
        }}
      >
        <button
          type="button"
          aria-label="Search category"
          className="flex shrink-0 items-center gap-1.5 rounded text-text-muted
            focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-focus-ring"
        >
          {current.label}
          <DownIcon
            aria-hidden
            className={`size-3 transition-transform duration-200 motion-reduce:transition-none ${
              open ? "rotate-180" : ""
            }`}
          />
        </button>
      </Dropdown>
    </div>
  );
}