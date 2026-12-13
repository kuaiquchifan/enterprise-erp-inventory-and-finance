from __future__ import annotations

import argparse
import hashlib
from datetime import datetime, timedelta
from decimal import Decimal
from pathlib import Path
import sys

# 允许直接运行 myserver/scripts/init_db.py
PROJECT_ROOT = Path(__file__).resolve().parents[2]
if str(PROJECT_ROOT) not in sys.path:
    sys.path.insert(0, str(PROJECT_ROOT))

from sqlalchemy import Column, DateTime, ForeignKey, Integer, String, Boolean
from sqlalchemy.exc import SQLAlchemyError

from myserver.core.db import engine, SessionLocal, Base

from myserver.models.account import Account
from myserver.models.business_document import BusinessDocument
from myserver.models.business_document_detail import BusinessDocumentDetail
from myserver.models.finance_detail import FinanceDetail
from myserver.models.finance_entry import FinanceEntry
from myserver.models.inventory_ledger import InventoryLedger
from myserver.models.loginlog import LoginLog
from myserver.models.master_data import MasterData
from myserver.models.organization import Organization
from myserver.models.partner import Partner
from myserver.models.permission import Permission
from myserver.models.product import Product
from myserver.models.role import Role
from myserver.models.user import User
from myserver.models.warehouse import Warehouse
from myserver.models.department import Department


BASE_TIME = datetime(2026, 1, 1, 9, 0, 0)


def make_password(password: str) -> str:
    """
    模拟环境密码。
    """
    return hashlib.sha256(f"demo:{password}".encode("utf-8")).hexdigest()


def dt(day_offset: int = 0, hour: int = 9) -> datetime:
    return BASE_TIME + timedelta(days=day_offset, hours=hour - 9)


def money(value: str | int) -> Decimal:
    return Decimal(str(value)).quantize(Decimal("0.01"))


def create_schema(reset: bool = False) -> None:
    if reset:
        print("正在删除所有业务表...")
        Base.metadata.drop_all(bind=engine)

    print("正在创建数据表...")
    Base.metadata.create_all(bind=engine)
    print("数据表创建完成")


def seed_organizations(session) -> tuple[list[Organization], list[Department]]:
    company = Organization(
        name="星河贸易集团有限公司",
        code="ORG-HQ",
        type="company",
        is_active=True,
        created_at=dt(),
        updated_at=dt(),
    )
    session.add(company)
    session.flush()

    organization_data = [
        ("ORG-FIN", "财务部", "department"),
        ("ORG-SALES", "销售部", "department"),
        ("ORG-PUR", "采购部", "department"),
        ("ORG-WH", "仓储中心", "department"),
        ("ORG-IT", "信息技术部", "department"),
        ("ORG-SH", "华东分公司", "branch"),
    ]

    organizations = [company]
    for offset, (code, name, org_type) in enumerate(
        organization_data, start=1
    ):
        organizations.append(
            Organization(
                parent_id=company.id,
                name=name,
                code=code,
                type=org_type,
                is_active=True,
                created_at=dt(offset),
                updated_at=dt(offset),
            )
        )

    session.add_all(organizations[1:])
    session.flush()

    department_data = [
        ("DEPT-HR", "人力资源部"),
        ("DEPT-FIN", "财务部"),
        ("DEPT-SALES", "销售部"),
        ("DEPT-PUR", "采购部"),
        ("DEPT-WH", "仓储部"),
        ("DEPT-IT", "信息技术部"),
    ]

    departments = [
        Department(
            organization_id=company.id,
            code=code,
            name=name,
            is_active=True,
            created_at=dt(index),
            updated_at=dt(index),
        )
        for index, (code, name) in enumerate(department_data, start=1)
    ]

    session.add_all(departments)
    session.flush()

    return organizations, departments


def seed_master_data(
    session, organizations: list[Organization]
) -> list[MasterData]:
    company_id = organizations[0].id

    master_data_rows = [
        # 计量单位
        ("UNIT", "PCS", "件", "piece", 1, {"symbol": "pcs"}),
        ("UNIT", "BOX", "箱", "box", 2, {"symbol": "box"}),
        ("UNIT", "KG", "千克", "kilogram", 3, {"symbol": "kg"}),
        # 商品分类
        ("PRODUCT_CATEGORY", "OFFICE", "办公设备", "office", 1, {}),
        ("PRODUCT_CATEGORY", "COMPUTER", "电脑配件", "computer", 2, {}),
        ("PRODUCT_CATEGORY", "SUPPLY", "办公耗材", "supply", 3, {}),
        # 品牌
        ("BRAND", "HP", "惠普", "hp", 1, {}),
        ("BRAND", "DELL", "戴尔", "dell", 2, {}),
        ("BRAND", "LENOVO", "联想", "lenovo", 3, {}),
        ("BRAND", "XINHE", "星河办公", "xinhe", 4, {}),
    ]

    records = [
        MasterData(
            organization_id=company_id,
            group_code=group_code,
            code=code,
            name=name,
            value=value,
            sort_order=sort_order,
            extra=extra,
            is_active=True,
        )
        for group_code, code, name, value, sort_order, extra in master_data_rows
    ]

    session.add_all(records)
    session.flush()

    return records


def seed_permissions(session) -> list[Permission]:
    permissions = [
        Permission(
            code="dashboard:view",
            name="查看仪表盘",
            resource_type="menu",
            module="dashboard",
            resource="/dashboard",
            action="view",
        ),
        Permission(
            code="product:view",
            name="查看商品",
            resource_type="menu",
            module="inventory",
            resource="/products",
            action="view",
        ),
        Permission(
            code="product:create",
            name="新增商品",
            resource_type="button",
            module="inventory",
            resource="/products",
            action="create",
        ),
        Permission(
            code="document:approve",
            name="审批业务单据",
            resource_type="button",
            module="business",
            resource="/documents",
            action="approve",
        ),
        Permission(
            code="inventory:export",
            name="导出库存",
            resource_type="button",
            module="inventory",
            resource="/inventory",
            action="export",
        ),
        Permission(
            code="finance:view",
            name="查看财务凭证",
            resource_type="menu",
            module="finance",
            resource="/finance/entries",
            action="view",
        ),
        Permission(
            code="finance:post",
            name="过账财务凭证",
            resource_type="button",
            module="finance",
            resource="/finance/entries",
            action="approve",
        ),
        Permission(
            code="report:view",
            name="查看经营报表",
            resource_type="menu",
            module="report",
            resource="/reports",
            action="view",
        ),
    ]

    session.add_all(permissions)
    session.flush()

    return permissions


def seed_roles(
    session, organizations: list[Organization]
) -> list[Role]:
    company_id = organizations[0].id

    role_data = [
        ("ADMIN", "系统管理员", True, "拥有系统全部管理权限"),
        ("FIN_MANAGER", "财务经理", False, "负责财务凭证审核和财务报表"),
        ("PURCHASER", "采购专员", False, "负责采购申请和采购单据"),
        ("SALESPERSON", "销售专员", False, "负责销售报价和销售订单"),
        ("WAREHOUSE", "仓库管理员", False, "负责商品入库、出库和盘点"),
        ("AUDITOR", "审计员", False, "负责单据及库存数据审计"),
    ]

    roles = [
        Role(
            organization_id=company_id,
            code=code,
            name=name,
            is_system=is_system,
            is_active=True,
            description=description,
            created_at=dt(index),
        )
        for index, (code, name, is_system, description) in enumerate(
            role_data, start=1
        )
    ]

    session.add_all(roles)
    session.flush()

    return roles


def seed_users(
    session,
    organizations: list[Organization],
) -> list[User]:
    company_id = organizations[0].id
    org_by_code = {org.code: org for org in organizations}

    user_data = [
        ("admin", "张明", "13800001000", "admin@xinghe.example.com", "系统管理员", "ORG-IT"),
        ("xiaohuali", "李晓华", "13800001001", "finance@xinghe.example.com", "财务经理", "ORG-FIN"),
        ("jianguowang", "王建国", "13800001002", "purchase@xinghe.example.com", "采购主管", "ORG-PUR"),
        ("jingchen", "陈静", "13800001003", "sales@xinghe.example.com", "销售主管", "ORG-SALES"),
        ("qiangzhao", "赵强", "13800001004", "warehouse@xinghe.example.com", "仓库主管", "ORG-WH"),
        ("yuzhou", "周雨", "13800001005", "auditor@xinghe.example.com", "内部审计员", "ORG-FIN"),
    ]
    users = []
    for index, (username, name, phone, email, position, org_code) in enumerate(
        user_data, start=1
    ):
        department_id = org_by_code[org_code].id
        users.append(
            User(
                organization_id=company_id,
                department_id=department_id,
                username=username,
                name=name,
                phone=phone,
                email=email,
                password=make_password("password123"),
                avatar_url=f"/avatars/user-{index}.png",
                position=position,
                status="active",
                last_login_at=dt(index, 8 + index % 4),
                created_at=dt(index),
            )
        )

    session.add_all(users)
    session.flush()

    return users


def seed_partners(
    session, organizations: list[Organization]
) -> list[Partner]:
    company_id = organizations[0].id

    partner_data = [
        (
            "SUP-001",
            "上海数码科技有限公司",
            "supplier",
            "刘军",
            "021-61000001",
            "liujun@supplier.example.com",
            "91310000MA1SUP001",
        ),
        (
            "SUP-002",
            "苏州宏图办公用品有限公司",
            "supplier",
            "张婷",
            "0512-62000002",
            "zhangting@supplier.example.com",
            "91320500MA1SUP002",
        ),
        (
            "CUS-001",
            "南京启航教育科技有限公司",
            "customer",
            "王芳",
            "025-63000003",
            "wangfang@customer.example.com",
            "91320100MA1CUS001",
        ),
        (
            "CUS-002",
            "杭州云帆网络技术有限公司",
            "customer",
            "李俊",
            "0571-64000004",
            "lijun@customer.example.com",
            "91330100MA1CUS002",
        ),
        (
            "CUS-003",
            "宁波海天商贸有限公司",
            "customer",
            "陈磊",
            "0574-65000005",
            "chenlei@customer.example.com",
            "91330200MA1CUS003",
        ),
        (
            "PAR-001",
            "常州华润企业服务有限公司",
            "both",
            "赵敏",
            "0519-66000006",
            "zhaomin@partner.example.com",
            "91320400MA1PAR001",
        ),
    ]

    partners = []
    for index, (
        code,
        name,
        partner_type,
        contact,
        phone,
        email,
        tax_number,
    ) in enumerate(partner_data, start=1):
        partners.append(
            Partner(
                organization_id=company_id,
                code=code,
                name=name,
                type=partner_type,
                contact_name=contact,
                phone=phone,
                email=email,
                address=f"示例市示例区产业大道{index * 100}号",
                tax_number=tax_number,
                bank_account=f"622202020000000{index:04d}",
                credit_limit=money(500000 + index * 100000),
                contacts=(
                    '[{"name":"'
                    + contact
                    + '","phone":"'
                    + phone
                    + '"}]'
                ),
                is_active=True,
                created_at=dt(index),
                updated_at=dt(index),
            )
        )

    session.add_all(partners)
    session.flush()

    return partners


def seed_warehouses(
    session,
    organizations: list[Organization],
    users: list[User],
) -> list[Warehouse]:
    company_id = organizations[0].id

    warehouses = [
        Warehouse(
            organization_id=company_id,
            code="WH-SH-01",
            name="上海中心仓",
            type="warehouse",
            address="上海市浦东新区示范路100号",
            manager_id=users[4].id,
            is_active=True,
            created_at=dt(),
            updated_at=dt(),
        ),
        Warehouse(
            organization_id=company_id,
            code="WH-HZ-01",
            name="杭州周转仓",
            type="warehouse",
            address="杭州市余杭区仓储路88号",
            manager_id=users[4].id,
            is_active=True,
            created_at=dt(1),
            updated_at=dt(1),
        ),
    ]

    session.add_all(warehouses)
    session.flush()

    warehouses.extend(
        [
            Warehouse(
                organization_id=company_id,
                parent_id=warehouses[0].id,
                code="AREA-A01",
                name="上海仓A区",
                type="area",
                manager_id=users[4].id,
                is_active=True,
                created_at=dt(2),
                updated_at=dt(2),
            ),
            Warehouse(
                organization_id=company_id,
                parent_id=warehouses[0].id,
                code="LOC-A01-01",
                name="A区01号库位",
                type="location",
                manager_id=users[4].id,
                is_active=True,
                created_at=dt(3),
                updated_at=dt(3),
            ),
            Warehouse(
                organization_id=company_id,
                parent_id=warehouses[1].id,
                code="AREA-HZ-B",
                name="杭州仓B区",
                type="area",
                manager_id=users[4].id,
                is_active=True,
                created_at=dt(4),
                updated_at=dt(4),
            ),
            Warehouse(
                organization_id=company_id,
                parent_id=warehouses[1].id,
                code="LOC-HZ-B01",
                name="杭州仓B区01号库位",
                type="location",
                manager_id=users[4].id,
                is_active=True,
                created_at=dt(5),
                updated_at=dt(5),
            ),
        ]
    )

    session.add_all(warehouses[2:])
    session.flush()

    return warehouses


def seed_products(
    session,
    organizations: list[Organization],
    master_data: list[MasterData],
) -> list[Product]:
    company_id = organizations[0].id

    by_code = {item.code: item for item in master_data}
    unit_id = by_code["PCS"].id
    category_computer = by_code["COMPUTER"].id
    category_supply = by_code["SUPPLY"].id
    category_office = by_code["OFFICE"].id

    product_data = [
        (
            "SKU-NB-001",
            "戴尔Latitude 5440笔记本电脑",
            "NB-5440",
            category_computer,
            by_code["DELL"].id,
            7200,
            8999,
            7350,
            False,
            True,
            0,
        ),
        (
            "SKU-NB-002",
            "联想ThinkPad T14笔记本电脑",
            "NB-T14",
            category_computer,
            by_code["LENOVO"].id,
            7600,
            9499,
            7720,
            False,
            True,
            0,
        ),
        (
            "SKU-DIS-001",
            "惠普27英寸显示器",
            "DIS-HP27",
            category_office,
            by_code["HP"].id,
            1250,
            1699,
            1280,
            False,
            True,
            0,
        ),
        (
            "SKU-KBD-001",
            "无线办公键盘鼠标套装",
            "KBD-001",
            category_computer,
            by_code["XINHE"].id,
            88,
            139,
            90,
            False,
            False,
            0,
        ),
        (
            "SKU-PAP-001",
            "A4复印纸80克",
            "PAP-A4-80",
            category_supply,
            by_code["XINHE"].id,
            22,
            32,
            22.5,
            True,
            False,
            730,
        ),
        (
            "SKU-INK-001",
            "黑色激光打印机硒鼓",
            "INK-BK-01",
            category_supply,
            by_code["HP"].id,
            185,
            269,
            190,
            True,
            False,
            540,
        ),
        (
            "SKU-CHAIR-001",
            "人体工学办公椅",
            "CHAIR-ERG01",
            category_office,
            by_code["XINHE"].id,
            680,
            999,
            700,
            False,
            False,
            0,
        ),
        (
            "SKU-SSD-001",
            "联想1TB固态硬盘",
            "SSD-LNV-1TB",
            category_computer,
            by_code["LENOVO"].id,
            390,
            529,
            398,
            True,
            True,
            0,
        ),
    ]

    products = []
    for index, row in enumerate(product_data, start=1):
        (
            sku,
            name,
            specification,
            category_id,
            brand_id,
            purchase_price,
            sale_price,
            average_cost,
            track_batch,
            track_serial,
            shelf_life_days,
        ) = row

        products.append(
            Product(
                organization_id=company_id,
                sku=sku,
                name=name,
                barcode=f"69012345{index:04d}",
                category_id=category_id,
                brand_id=brand_id,
                unit_id=unit_id,
                specification=specification,
                purchase_price=money(purchase_price),
                sale_price=money(sale_price),
                average_cost=money(average_cost),
                min_stock=money(10),
                max_stock=money(500),
                track_batch=track_batch,
                track_serial=track_serial,
                shelf_life_days=shelf_life_days,
                extra=f'{{"source":"seed","sequence":{index}}}',
                is_active=True,
                created_at=dt(index),
                updated_at=dt(index),
            )
        )

    session.add_all(products)
    session.flush()

    return products


def seed_accounts(
    session, organizations: list[Organization]
) -> list[Account]:
    company_id = organizations[0].id

    accounts = [
        Account(
            organization_id=company_id,
            code="1001",
            name="库存现金",
            type="cash",
            direction="debit",
            opening_balance=money(50000),
            is_active=True,
            created_at=dt(),
            updated_at=dt(),
        ),
        Account(
            organization_id=company_id,
            code="1002",
            name="银行存款",
            type="bank",
            direction="debit",
            bank_name="中国工商银行",
            bank_account_no="100200000001",
            opening_balance=money(2000000),
            is_active=True,
            created_at=dt(),
            updated_at=dt(),
        ),
        Account(
            organization_id=company_id,
            code="1122",
            name="应收账款",
            type="asset",
            direction="debit",
            opening_balance=money(350000),
            is_active=True,
            created_at=dt(),
            updated_at=dt(),
        ),
        Account(
            organization_id=company_id,
            code="1405",
            name="库存商品",
            type="asset",
            direction="debit",
            opening_balance=money(800000),
            is_active=True,
            created_at=dt(),
            updated_at=dt(),
        ),
        Account(
            organization_id=company_id,
            code="2202",
            name="应付账款",
            type="liability",
            direction="credit",
            opening_balance=money(420000),
            is_active=True,
            created_at=dt(),
            updated_at=dt(),
        ),
        Account(
            organization_id=company_id,
            code="6001",
            name="主营业务收入",
            type="income",
            direction="credit",
            opening_balance=money(0),
            is_active=True,
            created_at=dt(),
            updated_at=dt(),
        ),
        Account(
            organization_id=company_id,
            code="6401",
            name="主营业务成本",
            type="expense",
            direction="debit",
            opening_balance=money(0),
            is_active=True,
            created_at=dt(),
            updated_at=dt(),
        ),
        Account(
            organization_id=company_id,
            code="6602",
            name="管理费用",
            type="expense",
            direction="debit",
            opening_balance=money(0),
            is_active=True,
            created_at=dt(),
            updated_at=dt(),
        ),
    ]

    session.add_all(accounts)
    session.flush()

    accounts_by_code = {account.code: account for account in accounts}
    accounts_by_code["1001"].parent_id = accounts_by_code["1002"].id

    session.flush()

    return accounts


def seed_login_logs(session, users: list[User]) -> list[LoginLog]:
    logs = []

    for index, user in enumerate(users):
        logs.append(
            LoginLog(
                user_id=user.id,
                account=user.email,
                result="success" if index != 3 else "failed",
                failure_reason=None if index != 3 else "密码输入错误",
                ip_address=f"192.168.10.{10 + index}",
                user_agent="Mozilla/5.0 ERP-Web-Client",
                device_name=f"OFFICE-PC-{index + 1:02d}",
                created_at=dt(index, 8 + index % 3),
                updated_at=dt(index, 8 + index % 3),
            )
        )

    session.add_all(logs)
    session.flush()

    return logs


def seed_business_documents(
    session,
    organizations: list[Organization],
    departments: list[Department],
    partners: list[Partner],
    warehouses: list[Warehouse],
    users: list[User],
) -> list[BusinessDocument]:
    company_id = organizations[0].id

    document_data = [
        (
            "PO-202601-0001",
            "purchase_order",
            partners[0].id,
            None,
            warehouses[0].id,
            departments[3].id,
            users[2].id,
            "approved",
            184200,
        ),
        (
            "GRN-202601-0001",
            "purchase_receipt",
            partners[0].id,
            None,
            warehouses[0].id,
            departments[4].id,
            users[4].id,
            "completed",
            184200,
        ),
        (
            "SO-202601-0001",
            "sales_order",
            partners[2].id,
            warehouses[0].id,
            None,
            departments[2].id,
            users[3].id,
            "approved",
            122900,
        ),
        (
            "SO-202601-0002",
            "sales_order",
            partners[3].id,
            warehouses[1].id,
            None,
            departments[2].id,
            users[3].id,
            "completed",
            96880,
        ),
        (
            "TR-202601-0001",
            "inventory_transfer",
            None,
            warehouses[0].id,
            warehouses[1].id,
            departments[4].id,
            users[4].id,
            "completed",
            0,
        ),
        (
            "ADJ-202601-0001",
            "inventory_adjustment",
            None,
            None,
            warehouses[0].id,
            departments[4].id,
            users[4].id,
            "draft",
            0,
        ),
    ]

    documents = []
    for index, row in enumerate(document_data, start=1):
        (
            document_no,
            document_type,
            partner_id,
            warehouse_from_id,
            warehouse_to_id,
            department_id,
            created_by,
            status,
            total_amount,
        ) = row

        approval_status = "approved" if status in {"approved", "completed"} else "pending"
        approved_by = users[0].id if approval_status == "approved" else None

        documents.append(
            BusinessDocument(
                organization_id=company_id,
                document_no=document_no,
                document_type=document_type,
                business_date=dt(index + 5),
                due_date=dt(index + 25),
                partner_id=partner_id,
                warehouse_from_id=warehouse_from_id,
                warehouse_to_id=warehouse_to_id,
                department_id=department_id,
                created_by=created_by,
                approved_by=approved_by,
                status=status,
                approval_status=approval_status,
                total_amount=money(total_amount),
                discount_amount=money(0),
                tax_amount=money(total_amount) * Decimal("0.13")
                if total_amount
                else money(0),
                paid_amount=money(total_amount)
                if document_type in {"sales_order"}
                and status == "completed"
                else money(0),
                currency="CNY",
                remark=f"模拟{document_type}单据",
                extra='{"source":"seed","version":1}',
                created_at=dt(index + 5),
                updated_at=dt(index + 6),
            )
        )

    session.add_all(documents)
    session.flush()

    # 将入库单关联采购单，将部分销售单关联客户。
    documents[1].related_document_id = documents[0].id
    documents[2].related_document_id = documents[0].id
    documents[4].related_document_id = documents[1].id

    session.flush()

    return documents


def seed_business_document_details(
    session,
    documents: list[BusinessDocument],
    products: list[Product],
    master_data: list[MasterData],
    warehouses: list[Warehouse],
) -> list[BusinessDocumentDetail]:
    unit_id = next(item.id for item in master_data if item.code == "PCS")

    detail_specs = [
        # document, product, quantity, actual, price, warehouse, batch
        (0, 0, 20, 20, 7200, warehouses[0].id, "BATCH-NB-2601"),
        (0, 2, 30, 30, 1250, warehouses[0].id, "BATCH-DIS-2601"),
        (1, 0, 20, 20, 7200, warehouses[0].id, "BATCH-NB-2601"),
        (1, 2, 30, 28, 1250, warehouses[0].id, "BATCH-DIS-2601"),
        (2, 0, 10, 10, 8999, warehouses[0].id, None),
        (2, 3, 50, 50, 139, warehouses[0].id, None),
        (3, 2, 40, 40, 1699, warehouses[1].id, None),
        (3, 4, 200, 200, 32, warehouses[1].id, "PAPER-2602"),
        (4, 3, 20, 20, 90, warehouses[1].id, None),
        (4, 4, 100, 100, 22.5, warehouses[1].id, "PAPER-2602"),
        (5, 1, 2, 2, 7720, warehouses[0].id, "ADJ-2601"),
        (5, 5, 5, 5, 190, warehouses[0].id, "TONER-2601"),
    ]

    details = []
    for index, (
        document_index,
        product_index,
        quantity,
        actual_quantity,
        unit_price,
        warehouse_id,
        batch_no,
    ) in enumerate(detail_specs, start=1):
        quantity_decimal = money(quantity)
        unit_price_decimal = money(unit_price)
        discount_amount = money(0)
        tax_rate = money("13.00")

        amount = (
            quantity_decimal * unit_price_decimal - discount_amount
        ).quantize(Decimal("0.01"))

        details.append(
            BusinessDocumentDetail(
                document_id=documents[document_index].id,
                line_no=1 if index % 2 else 2,
                product_id=products[product_index].id,
                description=products[product_index].name,
                quantity=quantity_decimal,
                actual_quantity=money(actual_quantity),
                unit_id=unit_id,
                unit_price=unit_price_decimal,
                discount_amount=discount_amount,
                tax_rate=tax_rate,
                amount=amount,
                batch_no=batch_no,
                serial_no=(
                    f"SN-2601-{index:05d}"
                    if products[product_index].track_serial
                    else None
                ),
                warehouse_id=warehouse_id,
                remark="模拟业务明细",
            )
        )

    session.add_all(details)
    session.flush()

    return details


def seed_inventory_ledger(
    session,
    organizations: list[Organization],
    documents: list[BusinessDocument],
    details: list[BusinessDocumentDetail],
    users: list[User],
) -> list[InventoryLedger]:
    company_id = organizations[0].id

    movement_specs = [
        (2, "in", 20, 7200),
        (3, "in", 28, 1250),
        (4, "out", -10, 7350),
        (5, "out", -50, 90),
        (6, "out", -40, 1280),
        (7, "out", -200, 22.5),
        (8, "in", 20, 90),
        (9, "in", 100, 22.5),
    ]

    ledgers = []
    for index, (
        detail_index,
        movement_type,
        quantity,
        unit_cost,
    ) in enumerate(movement_specs, start=1):
        detail = details[detail_index]
        quantity_decimal = money(quantity)
        unit_cost_decimal = money(unit_cost)

        ledgers.append(
            InventoryLedger(
                organization_id=company_id,
                product_id=detail.product_id,
                warehouse_id=detail.warehouse_id,
                document_id=detail.document_id,
                document_line_id=detail.id,
                movement_type=movement_type,
                quantity=quantity_decimal,
                unit_cost=unit_cost_decimal,
                amount=(
                    quantity_decimal * unit_cost_decimal
                ).quantize(Decimal("0.01")),
                batch_no=detail.batch_no,
                serial_no=detail.serial_no,
                expiry_date=(
                    dt(700 + index)
                    if detail.batch_no and "PAPER" in detail.batch_no
                    else None
                ),
                occurred_at=dt(index + 10, 9 + index % 4),
                created_by=users[4].id,
            )
        )

    session.add_all(ledgers)
    session.flush()

    return ledgers


def seed_finance_entries(
    session,
    organizations: list[Organization],
    departments: list[Department],
    partners: list[Partner],
    documents: list[BusinessDocument],
    users: list[User],
) -> list[FinanceEntry]:
    company_id = organizations[0].id

    entry_data = [
        (
            "JE-202601-0001",
            "receipt",
            partners[2].id,
            documents[2].id,
            "收到南京启航销售货款",
        ),
        (
            "JE-202601-0002",
            "payment",
            partners[0].id,
            documents[1].id,
            "支付上海数码采购货款",
        ),
        (
            "JE-202601-0003",
            "journal",
            None,
            documents[2].id,
            "销售商品成本结转",
        ),
        (
            "JE-202601-0004",
            "receipt",
            partners[3].id,
            documents[3].id,
            "收到杭州云帆销售货款",
        ),
        (
            "JE-202601-0005",
            "expense",
            None,
            None,
            "支付一月份办公管理费用",
        ),
        (
            "JE-202601-0006",
            "transfer",
            None,
            None,
            "银行账户内部调拨",
        ),
    ]

    entries = []
    for index, (
        entry_no,
        entry_type,
        partner_id,
        document_id,
        description,
    ) in enumerate(entry_data, start=1):
        entries.append(
            FinanceEntry(
                organization_id=company_id,
                entry_no=entry_no,
                entry_type=entry_type,
                entry_date=dt(index + 15),
                partner_id=partner_id,
                related_document_id=document_id,
                department_id=departments[1].id,
                description=description,
                status="posted",
                approval_status="approved",
                created_by=users[1].id,
                approved_by=users[0].id,
                created_at=dt(index + 15, 9),
                posted_at=dt(index + 15, 10),
                updated_at=dt(index + 15, 10),
            )
        )

    session.add_all(entries)
    session.flush()

    return entries


def seed_finance_details(
    session,
    entries: list[FinanceEntry],
    accounts: list[Account],
    documents: list[BusinessDocument],
) -> list[FinanceDetail]:
    account_by_code = {account.code: account for account in accounts}

    # 每张凭证包含借贷平衡的两行。
    finance_specs = [
        (0, "1002", "debit", 122900, "收到销售货款", documents[2].id),
        (0, "1122", "credit", 122900, "冲销应收账款", documents[2].id),
        (1, "2202", "debit", 184200, "支付采购应付款", documents[1].id),
        (1, "1002", "credit", 184200, "银行支付采购款", documents[1].id),
        (2, "6401", "debit", 73500, "结转销售成本", documents[2].id),
        (2, "1405", "credit", 73500, "减少库存商品", documents[2].id),
        (3, "1002", "debit", 96880, "收到销售货款", documents[3].id),
        (3, "1122", "credit", 96880, "冲销应收账款", documents[3].id),
        (4, "6602", "debit", 12680, "办公管理费用", None),
        (4, "1002", "credit", 12680, "银行支付管理费用", None),
        (5, "1001", "debit", 50000, "账户内部增加库存现金", None),
        (5, "1002", "credit", 50000, "账户内部减少银行存款", None),
    ]

    details = []
    line_numbers = {index: 0 for index in range(len(entries))}

    for index, (
        entry_index,
        account_code,
        direction,
        amount,
        description,
        document_id,
    ) in enumerate(finance_specs, start=1):
        line_numbers[entry_index] += 1
        amount_decimal = money(amount)

        details.append(
            FinanceDetail(
                entry_id=entries[entry_index].id,
                line_no=line_numbers[entry_index],
                account_id=account_by_code[account_code].id,
                debit=amount_decimal if direction == "debit" else money(0),
                credit=amount_decimal if direction == "credit" else money(0),
                description=description,
                document_id=document_id,
                settled_amount=amount_decimal,
                created_at=dt(index + 15, 10),
                updated_at=dt(index + 15, 10),
            )
        )

    session.add_all(details)
    session.flush()

    return details


def validate_seed_counts(session) -> dict[str, int]:
    models = [
        Organization,
        Department,
        MasterData,
        Permission,
        Role,
        User,
        Partner,
        Warehouse,
        Product,
        Account,
        LoginLog,
        BusinessDocument,
        BusinessDocumentDetail,
        InventoryLedger,
        FinanceEntry,
        FinanceDetail,
    ]

    counts: dict[str, int] = {}

    for model in models:
        count = session.query(model).count()
        counts[model.__tablename__] = count

        if count < 5:
            raise RuntimeError(
                f"表 {model.__tablename__} 仅有 {count} 行，未达到至少5行"
            )

    return counts


def seed_database() -> dict[str, int]:
    session = SessionLocal()

    try:
        if session.query(Organization).count() > 0:
            raise RuntimeError(
                "数据库中已存在 organization 数据。"
                "若要重新初始化，请运行 --reset。"
            )

        organizations, departments = seed_organizations(session)
        master_data = seed_master_data(session, organizations)
        seed_permissions(session)
        seed_roles(session, organizations)
        users = seed_users(session, organizations)
        partners = seed_partners(session, organizations)
        warehouses = seed_warehouses(session, organizations, users)
        products = seed_products(session, organizations, master_data)
        accounts = seed_accounts(session, organizations)
        seed_login_logs(session, users)

        documents = seed_business_documents(
            session,
            organizations,
            departments,
            partners,
            warehouses,
            users,
        )

        details = seed_business_document_details(
            session,
            documents,
            products,
            master_data,
            warehouses,
        )

        seed_inventory_ledger(
            session,
            organizations,
            documents,
            details,
            users,
        )

        entries = seed_finance_entries(
            session,
            organizations,
            departments,
            partners,
            documents,
            users,
        )

        seed_finance_details(
            session,
            entries,
            accounts,
            documents,
        )

        counts = validate_seed_counts(session)
        session.commit()

        return counts

    except SQLAlchemyError:
        session.rollback()
        raise
    except Exception:
        session.rollback()
        raise
    finally:
        session.close()


def main() -> None:
    parser = argparse.ArgumentParser(
        description="创建 ERP 数据库表并初始化模拟数据"
    )
    parser.add_argument(
        "--reset",
        action="store_true",
        help="删除全部已注册业务表后重新创建并初始化",
    )
    args = parser.parse_args()

    if args.reset:
        print("警告：--reset 会删除全部业务表数据。")

    create_schema(reset=args.reset)
    counts = seed_database()

    print("\n初始化完成，各表数据量：")
    for table_name, count in counts.items():
        print(f"  {table_name:<30} {count:>3} 行")

    print("\n测试账号密码：password123")
    print("管理员账号：admin@xinghe.example.com")


if __name__ == "__main__":
    main()