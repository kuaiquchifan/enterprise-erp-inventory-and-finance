from myserver.core.db import Base
from sqlalchemy import Column, Integer, String, Boolean, DateTime, ForeignKey

# 权限模型，表示系统中的各类权限，如菜单权限、按钮权限、数据权限等
class Permission(Base):
    __tablename__ = 'permission'
    id = Column(Integer, primary_key=True, autoincrement=True)
    code = Column(String(255), nullable=False, unique=True)
    name = Column(String(255), nullable=False)
    resource_type = Column(String(50))  # menu / button / data / field
    module = Column(String(255))
    resource = Column(String(255))
    action = Column(String(50))  # view / create / edit / delete / approve / export
    parent_id = Column(Integer, ForeignKey('permission.id'))