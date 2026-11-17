import { ShopOutlined } from '@ant-design/icons';
import { ConfigProvider, Switch } from 'antd';
import ToggleSwitch from './ui/ToggleSwitch'; // For if we use custom ui components, waiting for finalized UI 
import ProfileFill from '~icons/iconamoon/profile-fill';
import HeartFilled from '~icons/ant-design/heart-filled';
import ShoppingCard from '~icons/at-icons/shopping-cart';
import { AutoComplete } from 'antd';

export default function NavBar(){
    return(<>
        <div className="bg-gray-500 sticky ">
            <div className='flex justify-between align-middle w-[80%] mx-auto'>
                <div className='my-2'>
                    <ConfigProvider
                        theme={{
                            components: {
                            Switch: {
                                handleBg : "#ffffff",
                                colorPrimary : "#1E1E1E",
                            },
                            },
                        }}
                        >
                        <Switch defaultChecked checkedChildren="bla" unCheckedChildren="fea"/>
                    </ConfigProvider>            
                    <ShopOutlined />
                </div>
                <div className='my-2'>
                    <ConfigProvider
                        theme={{
                            
                            components: {
                            Select: {
                                borderRadius : 0,
                            },
                            },
                        }}
                        >
                        <AutoComplete className='w-[18rem] h-full'/>
                    </ConfigProvider>  
                    
                </div>
                <div className='flex my-2 align-middle justify-center'>
                    <ProfileFill className="relative"/>
                    <HeartFilled />
                    <ShoppingCard />
                </div>
                <div>
                    <button className="font-ruqaa text-white bg-black p-2 m-1">ادخل الدكانة بالبزنس بتاعك</button>
                </div>
            </div>
        </div>
    </>);
}