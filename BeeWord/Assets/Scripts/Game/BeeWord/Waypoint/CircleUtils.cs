using System;
using UnityEngine;


public class CircleUtils
{
    //返回两圆外切点坐标
    public static Vector3[] getCircleTangentPointOut(Vector3 c1, float r1, Vector3 c2, float r2){
        float centerLine = getPointDistance(c1, c2);
        if(centerLine > Math.Abs(r1-r2)){
            //计算外切
            Vector3[] points = new Vector3[8];
            //圆心连线与圆1的交点
            Vector3 r1Point = ratioPoint(c1, c2, r1/centerLine);
            points[6] = r1Point;
            //圆心连线与圆2的交点
            Vector3 r2Point = ratioPoint(c1, c2, (centerLine-r2)/centerLine);
            points[7] = r2Point;
            //两元交点连线和两圆焦点在左边圆的角度
            float angleR1 = getAngle(r1, centerLine, r2);
            //两元交点连线和两圆焦点在右边圆的角度
            float angleR2 = getAngle(r2, centerLine, r1);
            //外切线与圆心连线的角度(0~90度之间的角度)
            float angle = (float) Math.Acos(Math.Abs(r1-r2)/centerLine);
            //两圆的交点
            points[4] = rotatePoint(r1Point, c1, angleR1);
            points[5] = rotatePoint(r2Point, c2, angleR2);
            if(r1>=r2){
                //切线与第一个圆的交点
                points[0] = rotatePoint(r1Point, c1, angle);
                points[1] = rotatePoint(r1Point, c1, -angle);
                //切线与第二个圆的交点
                points[2] = rotatePoint(r2Point, c2, -(float) (Math.PI-angle));
                points[3] = rotatePoint(r2Point, c2, (float) (Math.PI-angle));
            }else{
                //切线与第一个圆的交点
                points[0] = rotatePoint(r1Point, c1, (float) (Math.PI-angle));
                points[1] = rotatePoint(r1Point, c1, -(float) (Math.PI-angle));
                //切线与第二个圆的交点
                points[2] = rotatePoint(r2Point, c2, -angle);
                points[3] = rotatePoint(r2Point, c2, angle);
            }
            return points;
        }
        return null;
    }

    //返回两圆内切点坐标
    public static Vector3[] getCircleTangentPointIn(Vector3 c1, float r1, Vector3 c2, float r2){
        float centerLine = getPointDistance(c1, c2);
        if(centerLine > r1+r2){
            //计算内切
            Vector3[] points = new Vector3[7];
            //内切线焦点
            points[4] = new Vector3((c1.x*r2+c2.x*r1)/(r1+r2), (c1.y*r2+c2.y*r1)/(r1+r2));
            float l1 = centerLine*r1/(r1+r2);
            float l2 = centerLine*r2/(r1+r2);
            //圆心连线与圆1的交点
            points[5] = ratioPoint(c1, points[4], r1/l1);
            float angle = (float) Math.Acos(r1/l1);
            //第1个圆的切点
            points[0] = rotatePoint(points[5], c1, angle);
            points[1] = rotatePoint(points[5], c1, -angle);
            //圆心连线与圆2的交点
            points[6] = ratioPoint(points[4], c2, (l2-r2)/l2);
            //第2个圆的切点
            points[2] = rotatePoint(points[6], c2, -angle);
            points[3] = rotatePoint(points[6], c2, angle);
            return points;
        }
        return null;
    }

    //根据点 a, b, c位置距离为ab, bc, ac获取b点在ac上的垂点d，返回垂点d
    public static Vector3 getVerticalPoint( Vector3 a, Vector3 b, Vector3 c){
        float ab =getPointDistance(a, b);
        float ac =getPointDistance(a, c);
        float bc =getPointDistance(b, c);
        return getVerticalPoint(ab, ac, bc, a, c);
    }

    public static Vector3 getVerticalPoint(float ab,float ac, float bc, Vector3 a, Vector3 c){
        float angle = getAngle(ab, ac, bc);
        float ratio = (float) (Math.Cos(angle)*ab)/ac;
        return ratioPoint(a, c, ratio);
    }

    //返回两点之间的距离
    public static float getPointDistance(Vector3 a, Vector3 b){
        return (float) Math.Sqrt(Math.Pow(a.x-b.x,2)+Math.Pow(a.y-b.y, 2));
    }

    //根据点 a, b, c位置距离为ab, bc, ac获取a点角度
    public static float getAngle(float ab,float ac, float bc){
        return (float) Math.Acos((ab*ab+ac*ac-bc*bc)/(2*ab*ac));
    }

    //获取一个点，起始点到该点长度除以起始点到结束点长度的比例为ratio
    public static Vector3 ratioPoint(Vector3 startPoint, Vector3 endPoint, float ratio){
        if(startPoint == null){
            startPoint = new Vector3(0, 0);
        }
        Vector3 ret = new Vector3();
        float x = endPoint.x-startPoint.x;
        float y = endPoint.y-startPoint.y;
        ret.x = x*ratio+startPoint.x;
        ret.y = y*ratio+startPoint.y;
        return ret;
    }

    //空间一个点围绕center点旋转angle角度后的位置
    public static Vector3 rotatePoint(Vector3 point, Vector3 center, float angle){
        if(center == null){
            center = new Vector3(0, 0);
        }
        Vector3 ret = new Vector3();
        //获取相对位置
        float x = point.x-center.x;
        float y = point.y-center.y;
        //根据选择矩阵旋转后加上中心点位置
        ret.x = (float) ((x*Math.Cos(angle)-y*Math.Sin(angle))+center.x);
        ret.y = (float) ((x*Math.Sin(angle)+y*Math.Cos(angle))+center.y);
        return ret;
    }
}

