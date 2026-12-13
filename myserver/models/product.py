from myserver.core.db import Base
from sqlalchemy import Column, Integer, String, Boolean, DateTime, ForeignKey, Numeric

# 商品模型，表示系统中的商品信息
class Product(Base):
    __tablename__ = 'product'
    id = Column(Integer, primary_key=True, autoincrement=True)       # 商品主键，由数据库自动递增
    organization_id = Column(Integer, ForeignKey('organization.id')) # 所属公司或组织，关联 organization 表
    sku = Column(String(255), nullable=False, unique=True) # 商品编码，唯一
    name = Column(String(255), nullable=False) # 商品名称
    barcode = Column(String(255)) # 条形码
    category_id = Column(Integer, ForeignKey('master_data.id'))  # 商品分类，关联 master_data 表
    brand_id = Column(Integer, ForeignKey('master_data.id'))     # 品牌，关联 master_data 表
    unit_id = Column(Integer, ForeignKey('master_data.id'))      # 计量单位，关联 master_data 表
    specification = Column(String(255)) # 规格型号
    purchase_price = Column(Numeric(18, 2)) # 采购价格
    sale_price = Column(Numeric(18, 2)) # 销售价格
    average_cost = Column(Numeric(18, 2)) # 平均成本
    min_stock = Column(Numeric(18, 2)) # 最小库存
    max_stock = Column(Numeric(18, 2)) # 最大库存
    track_batch = Column(Boolean, default=False) # 是否批次管理
    track_serial = Column(Boolean, default=False) # 是否序列号管理
    shelf_life_days = Column(Integer) # 保质期天数
    extra = Column(String(255))  # 商品扩展信息；后续若保存 JSON，建议改用 JSON 字段类型 
    is_active = Column(Boolean, default=True)# 商品启用状态；通常停用商品而不是物理删除
    created_at = Column(DateTime) # 创建时间
    updated_at = Column(DateTime) # 更新时间